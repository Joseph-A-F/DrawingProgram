use std::collections::HashMap;

use dear_imgui_rs::TextureFormat::RGBA32;
use sdl3::{
    gpu::Texture,
    pixels::{Color, PixelFormat},
    rect::Rect,
    render::{FRect, TextureCreator},
    video::WindowContext,
};

///
/// # Drawing Canvas
///
///  - Chunk Class
///     - children only either 0 or 4
///     -
/// TODO preview chunk wireframes
///

pub struct Chunk<'a> {
    pub position: [i32; 2],
    pub size: i32,
    texture: sdl3::render::Texture<'a>,
}

impl<'a> Chunk<'a> {
    fn new(
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
        texture_creator: &'a TextureCreator<WindowContext>,
    ) -> Self {
        let mut texture = texture_creator
            .create_texture_target(PixelFormat::RGBA32, 800, 800)
            .expect("texture generation failed.");
        sdl_canvas.with_texture_canvas(&mut texture, |canvas| {
            canvas.set_draw_color(Color::WHITE);
            canvas.clear();
        });
        Self {
            position: [0, 0],
            size: 800,
            texture,
        }
    }

    fn render(
        &self,
        position: [i32; 2],
        zoom: i16,
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
    ) {
        let dest: Option<FRect> = Some(FRect::new(
            (self.position[0] + position[0]) as f32,
            (self.position[1] - position[1]) as f32,
            self.size as f32,
            self.size as f32,
        ));
        sdl_canvas.copy(&self.texture, None, dest);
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

    pub fn new(
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
        texture_creator: &'a sdl3::render::TextureCreator<WindowContext>,
    ) -> Self {
        let mut chunks: HashMap<[i32; 2], Chunk> = HashMap::new();
        chunks
            .entry([0, 0])
            .insert_entry(Chunk::new(sdl_canvas, &texture_creator));
        return Self {
            selected: false,
            chunks: chunks,
        };
    }

    pub fn render(
        &self,
        position: [i32; 2],
        zoom: i16,
        sdl_canvas: &mut sdl3::render::Canvas<sdl3::video::Window>,
    ) {
        for (key, layer) in self.chunks.iter() {
            layer.render(position, zoom, sdl_canvas);
        }
    }

    // TODO size func

    // TODO Paste Func
}
