use sdl3::video::WindowContext;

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
    pub position: [i128; 2],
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

    pub fn new(texture_creator: &'a sdl3::render::TextureCreator<WindowContext>) -> Self {
        let mut layer_zero = DrawingCanvas::new(texture_creator);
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
