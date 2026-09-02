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

#[derive(Debug, Clone, Copy)]
pub struct Color {
    pub r: i8,
    pub g: i8,
    pub b: i8,
}

///TODO:  Maybe ColorA and Color Could have shared implementations or smth.
#[derive(Debug, Clone, Copy)]
pub struct ColorA {
    pub r: i8,
    pub g: i8,
    pub b: i8,
    pub a: i8,
}
