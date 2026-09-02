use std::collections::HashMap;

use dear_imgui_rs::Condition::FirstUseEver;
use sdl3::{
    pixels::{Color, PixelFormat},
    render::{FRect, TextureCreator},
    video::WindowContext,
};

use sdl3::{event::Event, keyboard::Keycode};

use crate::misc::IVector2;

///
/// # Drawing Canvas
///
///  - Chunk Class
///     - children only either 0 or 4
///     -
/// TODO preview chunk wireframes

pub struct Chunk<'a> {
    pub position: IVector2,
    pub size: i32,
    texture: sdl3::render::Texture<'a>,
}

impl<'a> Chunk<'a> {
    fn new(
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
        texture_creator: &'a TextureCreator<WindowContext>,
    ) -> Self {
        let mut texture = texture_creator
            .create_texture_target(PixelFormat::RGBA32, 800, 800)
            .expect("texture generation failed.");

        let _ = sdl_canvas.with_texture_canvas(&mut texture, |canvas| {
            canvas.set_draw_color(Color::WHITE);
            canvas.clear();
        });

        Self {
            position: IVector2 { x: 0, y: 0 },
            size: 800,
            texture,
        }
    }

    fn render(
        &self,
        position: [i32; 2],
        zoom: i32,
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
    ) {
        let mut rect_size = (self.size + 10 * zoom) as f32;
        if rect_size < 40.0 {
            rect_size = 40.0;
        }
        let dest: Option<FRect> = Some(FRect::new(
            (self.position.x + position[0]) as f32,
            (self.position.y - position[1]) as f32,
            rect_size,
            rect_size,
        ));
        sdl_canvas.copy(&self.texture, None, dest);
    }
}

pub struct DrawingCanvas<'a> {
    pub selected: bool,
    pub chunks: HashMap<[i32; 2], Chunk<'a>>,
}
impl<'a> DrawingCanvas<'a> {
    // pub fn default() -> DrawingCanvas {
    //     return Self { selected: false };
    // }

    pub fn new(
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
        texture_creator: &'a sdl3::render::TextureCreator<WindowContext>,
    ) -> Self {
        let mut chunks: HashMap<[i32; 2], Chunk> = HashMap::new();
        chunks
            .entry([0, 0])
            .insert_entry(Chunk::new(sdl_canvas, &texture_creator));
        return Self {
            selected: false,
            chunks: chunks,
        };
    }

    pub fn render(
        &self,
        position: [i32; 2],
        zoom: i32,
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
    ) {
        for (key, layer) in self.chunks.iter() {
            layer.render(position, zoom, sdl_canvas);
        }
    }

    // TODO fn Viewport to Canvas Position

    // TODO fn Canvas Position to Viewport

    // TODO size func

    // TODO Paste Func
}

///Primary Data Structure for Program's file format
/// TODO Save and Load System
/// TODO Implementing DrawingCanvas
///
pub struct DrawingFile<'a> {
    /// name of the file
    pub name: String,
    /// Path the file is located, NOT THE ROOT OF THE FILE
    pub path: String,
    /// Layers of the drawing
    pub layers: Vec<DrawingCanvas<'a>>,
    /// Runtime position of the canvas from the viewport
    pub position: [i32; 2],
    /// viewport zoom
    /// - 0 should be the zoom where each chunk is precisely 800x800.
    pub zoom: i32,

    pub chunk_wireframe: bool,
    // pub color: [f32; 4],
}

impl<'a> DrawingFile<'a> {
    /// Generate new file, probably for testing
    pub fn new(
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
        texture_creator: &'a sdl3::render::TextureCreator<WindowContext>,
    ) -> Self {
        let mut layer_zero = DrawingCanvas::new(sdl_canvas, texture_creator);
        layer_zero.selected = true;
        // let mut layer_two = DrawingCanvas::default();
        // let mut layer_three = DrawingCanvas::default();
        let layers = vec![layer_zero];
        Self {
            name: "default_file".to_owned(),
            path: "./".to_owned(),
            layers,
            position: [0, 0],
            zoom: 0,
            chunk_wireframe: false,
        }
    }

    pub fn render(&self, sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>) {
        for layer in self.layers.iter() {
            layer.render(self.position, self.zoom, sdl_canvas);
        }
    }

    pub fn process_event(&mut self, event: &sdl3::event::Event) {
        match event {
            Event::KeyDown {
                timestamp,
                window_id,
                keycode,
                scancode,
                keymod,
                repeat,
                which,
                raw,
            } => match keycode.unwrap() {
                Keycode::R => {
                    self.position[0] = 0;
                    self.position[1] = 0;
                    self.zoom = 1;
                }
                _ => {}
            },
            Event::MouseMotion {
                mousestate,
                timestamp,
                window_id,
                which,
                x,
                y,
                xrel,
                yrel,
            } => {
                if mousestate.middle() || mousestate.right() {
                    self.position[0] += *xrel as i32;
                    self.position[1] -= *yrel as i32;
                }
            }
            Event::MouseWheel {
                timestamp,
                window_id,
                which,
                x,
                y,
                direction,
                mouse_x,
                mouse_y,
                integer_x,
                integer_y,
            } => {
                println!(
                    "mouse wheel {} {} {} {} {} {}",
                    x, y, mouse_x, mouse_y, integer_x, integer_y
                );
                self.zoom += integer_y;
                if self.zoom < -50 {
                    self.zoom = -50;
                }
                if self.zoom > 150 {
                    self.zoom = 150;
                }
            }
            _ => {}
        }
    }
}

#[cfg(test)]
mod tests {
    use std::any::{Any, TypeId};

    use crate::canvas::DrawingFile;

    #[test]
    fn thing() {
        // let result = DrawingFile::default();
        // assert!(result.type_id() == (TypeId::of::<DrawingFile>()));
    }
}

/// .Function to draw window for file information
pub fn draw_file_ui(ui: &mut dear_imgui_rs::Ui, file: &mut DrawingFile) {
    let window = ui
        .window(file.name.clone())
        .size([100.0, 100.0], FirstUseEver)
        .build(|| {
            // TODO:
            ui.menu_item("New (TODO)");
            ui.menu_item("Open (TODO)");
            ui.menu_item("Save (TODO)");
            ui.menu_item("Export (TODO)");
            ui.separator();

            ui.text(format!(
                "position: {},{}",
                file.position[0], file.position[1]
            ));
            // ui.color_picker4("label", &mut file.color);
            // ui.text(format!("path: {}", file.path));
            ui.text(format!("zoom: {}", file.zoom));
            ui.checkbox("preview chunk wireframe", &mut file.chunk_wireframe);
            ui.separator();
            ui.text("Layers");
            for (index, layer) in file.layers.iter_mut().enumerate() {
                let layer_selector = ui
                    .selectable_config(format!("  Layer {}", index))
                    .selected(layer.selected);

                if layer_selector.build() {
                    layer.selected = !layer.selected;
                }
            }
            // ui.list_box_config("Layers").build(ui, || {})
        });
}
