use sdl3::{pixels::PixelFormat, video::WindowContext};

struct Point {
    position: [i32; 2], // From the viewport window
}

pub struct Brush {
    pub color: [f32; 4],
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
            default_size: 5.0,
        }
    }

    ///
    pub fn push() {
        //
    }

    /// Texture Creator should only be needed in the brush rendering process
    pub fn pop() {}
}
