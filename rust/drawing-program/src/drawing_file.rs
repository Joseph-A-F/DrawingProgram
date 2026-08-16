use sdl3::{
    event::Event,
    keyboard::{Keycode, Scancode::R},
    mouse::MouseState,
    video::WindowContext,
};

use crate::drawing_canvas::DrawingCanvas;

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
    pub zoom: i16,
    pub chunk_wireframe: bool,
    // pub color: [f32; 4],
}

impl<'a> DrawingFile<'a> {
    /// Generate new file, probably for testing
    // pub fn default() -> DrawingFile {
    //     let mut layer_zero = DrawingCanvas::default();
    //     layer_zero.selected = true;
    //     // let mut layer_two = DrawingCanvas::default();
    //     // let mut layer_three = DrawingCanvas::default();
    //     let layers = vec![layer_zero];
    //     Self {
    //         name: "default_file".to_owned(),
    //         path: "./".to_owned(),
    //         layers,
    //         position: [0, 0],
    //         zoom: 0,
    //         chunk_wireframe: false,
    //     }
    // }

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

    pub fn process_event(&mut self, event: sdl3::event::Event) {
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
                    self.position[0] += xrel as i32;
                    self.position[1] -= yrel as i32;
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
                self.position[0] += x as i32;
                self.position[1] += y as i32;
            }
            _ => {}
        }
    }
}

#[cfg(test)]
mod tests {
    use std::any::{Any, TypeId};

    use crate::drawing_file::DrawingFile;

    #[test]
    fn thing() {
        // let result = DrawingFile::default();
        // assert!(result.type_id() == (TypeId::of::<DrawingFile>()));
    }
}
