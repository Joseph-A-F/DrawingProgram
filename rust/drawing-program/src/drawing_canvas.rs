pub struct DrawingCanvas {
    pub selected: bool,
}
impl DrawingCanvas {
    pub fn default() -> DrawingCanvas {
        return Self { selected: false };
    }
}
