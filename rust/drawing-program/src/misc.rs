#[derive(Debug, Clone, Copy)]
pub struct IVector2 {
    pub x: i32,
    pub y: i32,
}

#[derive(Debug, Clone, Copy)]
pub struct FVector2 {
    pub x: f32,
    pub y: f32,
}

///TODO:  Conversion Functions. Investigate how I should be doing this.  
#[derive(Debug, Clone, Copy)]
pub struct Color {
    pub r: f32,
    pub g: f32,
    pub b: f32,
    pub a: f32,
}

impl Color {
    pub fn to_rgba_f32(self) -> [f32; 4] {
        todo!()
    }

    pub fn to_rgb_u8(self) -> [u8; 3] {
        todo!()
    }

    pub fn to_rgba_u8(self) -> [u8; 4] {
        todo!()
    }
 
    pub(crate) fn to_sdl(&self) -> sdl3::pixels::Color {
        todo!()
    }
}
