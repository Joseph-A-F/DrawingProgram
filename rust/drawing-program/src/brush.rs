use dear_imgui_rs::{Condition::FirstUseEver, MouseSource::Pen};
use sdl3::{
    event::Event,
    keyboard::Keycode,
    mouse::MouseButton,
    pen::PenAxis,
    pixels::PixelFormat,
    rect::Rect,
    render::Canvas,
    video::{Window, WindowContext},
};

use crate::misc::FVector2;

const BRUSH_SCALE_FACTOR: f32 = 10.0;

struct Point {
    pub position: FVector2, // From the viewport window
    pub weight: f32,        // Brush Size
}

/// TODO This should be written to only require a texture only in situations that genuinely need it.
///  - Drawing the preview of the brush stroke
///  - Rendering the final texture of the brush stroke that gets sent to the layer
///
pub struct Brush {
    pub color: [f32; 4],
    pub contact: bool,
    pub brush_size: f32,
    pub stroke: Vec<Point>,
    pub erase: bool,
    pub default_size: f32,
}

impl<'a> Brush {
    pub fn new() -> Brush {
        Self {
            color: [0.0, 0.0, 0.0, 1.0],
            brush_size: 5.0,
            stroke: Vec::default(),
            erase: false,
            contact: false,
            default_size: 5.0,
        }
    }

    /// Brush contacts canvas
    ///
    pub fn push(&mut self, position: FVector2, weight: f32) {
        let contact_data = Point { position, weight };
        self.stroke.push(contact_data);
    }

    /// User has finished brush stroke.
    /// Texture Creator should only be needed in the brush rendering process
    ///
    pub fn pop(&mut self) {
        // TODO Rendering
        self.stroke.clear();
        // TODO Returning texture of brush stroke.
    }

    /// Rendering overlay for drawing the preview of the canvas
    /// Won't need a texture. probably..
    pub fn render(&mut self, sdl_canvas: &mut Canvas<Window>) {
        sdl_canvas.set_draw_color(sdl3::pixels::Color {
            r: self.color[0] as u8,
            g: self.color[1] as u8,
            b: self.color[2] as u8,
            a: self.color[3] as u8,
        });
        for point in self.stroke.iter() {
            let real_size = point.weight * self.brush_size;
            sdl_canvas.draw_rect(Rect::new(
                (point.position.x - (real_size / 2.0)) as i32,
                (point.position.y - (real_size / 2.0)) as i32,
                (real_size) as u32,
                (real_size) as u32,
            ));
        }
    }

    pub fn process_event(&mut self, event: &sdl3::event::Event) {
        match event {
            Event::KeyDown {
                keycode: Some(Keycode::RightBracket),
                ..
            } => {
                self.brush_size += BRUSH_SCALE_FACTOR;
            }
            Event::KeyDown {
                keycode: Some(Keycode::LeftBracket),
                ..
            } => {
                self.brush_size -= BRUSH_SCALE_FACTOR;
                if self.brush_size <= 0.0 {
                    self.brush_size = 0.0;
                }
            }
            Event::MouseButtonDown {
                timestamp,
                window_id,
                which,
                mouse_btn,
                clicks,
                x,
                y,
            } => {
                if *mouse_btn == MouseButton::Left && event.is_mouse() {
                    self.contact = true;
                }
                self.push(FVector2 { x: *x, y: *y }, 1.0);
            }
            Event::MouseMotion {
                timestamp,
                window_id,
                which,
                mousestate,
                x,
                y,
                xrel,
                yrel,
            } => {
                if self.contact && event.is_mouse() {
                    self.push(FVector2 { x: *x, y: *y }, 1.0);
                }
            }
            Event::MouseButtonUp {
                timestamp,
                window_id,
                which,
                mouse_btn,
                clicks,
                x,
                y,
            } => {
                if self.contact == true && *mouse_btn == MouseButton::Left && event.is_mouse() {
                    self.contact = false;
                    self.pop();
                }
            }
            Event::PenDown {
                timestamp,
                which,
                window,
                x,
                y,
                eraser,
            } => {
                self.contact = true;
                self.push(FVector2 { x: *x, y: *y }, 0.0);
            }
            Event::PenAxis {
                timestamp,
                which,
                window,
                x,
                y,
                axis,
                value,
            } => {
                if axis == &PenAxis::Pressure && event.is_pen() {
                    self.push(FVector2 { x: *x, y: *y }, *value);
                }
            }
            _ => {}
        }
    }
}

pub fn draw_brush_ui(ui: &mut dear_imgui_rs::Ui, brush: &mut Brush) {
    let window = ui
        .window("Brush")
        .size([100.0, 100.0], FirstUseEver)
        .build(|| {
            ui.text(format!("contact: {}", brush.contact));
            if brush.contact {
                ui.text(format!(
                    "data points for brush stroke: {}",
                    brush.stroke.len()
                ));
                ui.separator();
                let last_point = brush.stroke.last().clone();
                if last_point.is_some() {
                    let viewport_position = last_point.unwrap().position;
                    ui.text(format!(
                        "position: {},{}",
                        viewport_position.x, viewport_position.y
                    ));

                    ui.text(format!("weight: {}", last_point.unwrap().weight));
                }
            }
            ui.separator();
            ui.color_picker4("Color: ", &mut brush.color);
            ui.separator();
            ui.checkbox("Eraser (Toggle B)", &mut brush.erase);
            ui.group(|| {
                ui.horizontal("brush_size", [0.5, 0.5], 0.0, || {
                    ui.slider_f32("", &mut brush.brush_size, 0.0, 100.0);
                    if ui.button("Reset Size") {
                        brush.brush_size = brush.default_size;
                    }
                });
            });
        });
}
