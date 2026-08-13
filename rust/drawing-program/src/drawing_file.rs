use crate::drawing_canvas::DrawingCanvas;

//Primary Data Structure for Program's file format
pub struct DrawingFile {
    /// name of the file
    pub name: String,
    /// Path the file is located, NOT THE ROOT OF THE FILE
    pub path: String,
    /// Layers of the drawing
    pub layers: Vec<DrawingCanvas>,
    /// Position of the canvas
    pub position: [i128; 2],
    /// Zoom\n
    /// 0 should be the zoom where each chunk is precisely 800x800.
    pub zoom: i16,
    // pub color: [f32; 4],
}

impl DrawingFile {
    /// Generate new file, probably for testing
    pub fn default() -> DrawingFile {
        Self {
            name: "default_file".to_owned(),
            path: "./".to_owned(),
            layers: vec![DrawingCanvas::default()],
            position: [0, 0],
            zoom: 0,
        }
    }
}

#[cfg(test)]
mod tests {
    use std::any::{Any, TypeId};

    use crate::drawing_file::DrawingFile;

    #[test]
    fn thing() {
        let result = DrawingFile::default();
        assert!(result.type_id() == (TypeId::of::<DrawingFile>()));
    }
}
