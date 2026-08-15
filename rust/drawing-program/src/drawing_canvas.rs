use std::collections::HashMap;

use dear_imgui_rs::TextureFormat::RGBA32;
use sdl3::{gpu::Texture, pixels::PixelFormat, render::TextureCreator, video::WindowContext};

///
/// # Drawing Canvas
///
///  - Chunk Class
///     - children only either 0 or 4
///     -
///
///

pub struct Chunk<'a> {
    pub position: [i32; 2],
    pub size: i32,
    texture: sdl3::render::Texture<'a>,
}

impl<'a> Chunk<'a> {
    fn new(texture_creator: &'a TextureCreator<WindowContext>) -> Self {
        let texture = texture_creator
            .create_texture_target(PixelFormat::RGBA32, 800, 800)
            .expect("texture generation failed.");

        Self {
            position: [0, 0],
            size: 800,
            texture,
        }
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

    pub fn new(texture_creator: &'a sdl3::render::TextureCreator<WindowContext>) -> Self {
        let mut chunks: HashMap<[i32; 2], Chunk> = HashMap::new();
        chunks
            .entry([0, 0])
            .insert_entry(Chunk::new(&texture_creator));
        return Self {
            selected: false,
            chunks: chunks,
        };
    }

    // TODO size func

    // TODO Paste Func
}
