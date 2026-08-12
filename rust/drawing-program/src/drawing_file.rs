use crate::drawing_canvas::DrawingCanvas;

//Primary Data Structure for Program's file format
pub struct DrawingFile {
    pub name: String,               // name of the file
    pub path: String,               // Path the file is located, NOT THE ROOT OF THE FILE
    pub layers: Vec<DrawingCanvas>, // Layers of the drawing
    pub position: [i128; 2],
}

impl DrawingFile {
    /// Generate new file, probably for testing
    pub(crate) fn default() -> DrawingFile {
        Self {
            name: "default_file".to_owned(),
            path: "./".to_owned(),
            layers: vec![DrawingCanvas::default()],
            position: [0, 0],
        }
    }
}
