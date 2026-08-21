use dear_imgui_rs::Condition::FirstUseEver;
use sdl3::{
    event::Event,
    mouse::MouseButton,
    pixels::PixelFormat,
    render::Canvas,
    video::{Window, WindowContext},
};

use crate::misc::FVector2;

struct Point {
    position: [i32; 2], // From the viewport window
}

pub struct Brush {
    pub color: [f32; 4],
    pub contact: bool,
    pub brush_size: f32,
    pub erase: bool,
    pub default_size: f32,
}

impl<'a> Brush {
    pub fn new() -> Brush {
        Self {
            color: [0.0, 0.0, 0.0, 1.0],
            brush_size: 5.0,
            erase: false,
            contact: false,
            default_size: 5.0,
        }
    }

    ///
    pub fn push(&mut self, position: FVector2, weight: f32) {
        //
        // println!("press..");
    }

    /// Texture Creator should only be needed in the brush rendering process
    pub fn pop(&mut self) {}

    // Rendering overlay for drawing the preview of the canvas
    pub fn render(sdl_canvas: &mut Canvas<Window>) {}

    pub fn process_event(&mut self, event: &sdl3::event::Event) {
        match event {
            Event::MouseButtonDown {
                timestamp,
                window_id,
                which,
                mouse_btn,
                clicks,
                x,
                y,
            } => {
                if *mouse_btn == MouseButton::Left {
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
                if self.contact {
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
                if self.contact == true && *mouse_btn == MouseButton::Left {
                    self.contact = false;
                    self.pop();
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
                ui.text(format!("stroke size: TODO"));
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
