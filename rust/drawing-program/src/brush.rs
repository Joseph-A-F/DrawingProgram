pub struct Brush {
    pub color: [f32; 4],
    pub brush_size: f32,
    pub erase: bool,
    pub default_size: f32,
}

impl Brush {
    pub fn default() -> Brush {
        Self {
            color: [0.0, 0.0, 0.0, 1.0],
            brush_size: 5.0,
            erase: false,
            default_size: 5.0,
        }
    }
}
