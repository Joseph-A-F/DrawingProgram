use crate::brush::{Brush, draw_brush_ui};
use crate::canvas::{DrawingFile, draw_file_ui};
pub(crate) use crate::window_config::*;
use dear_imgui_rs::Condition::FirstUseEver;
use dear_imgui_rs::Context;
use dear_imgui_sdl3::Sdl3RendererBackend;
use sdl3::VideoSubsystem;
use sdl3::keyboard::Scancode::Cancel;
use sdl3::render::TextureCreator;
use sdl3::sys::metadata::video;
use sdl3::video::WindowContext;
use sdl3::{event::Event, pixels::Color, video::Window};
use std::io::Write;
use std::{fs::File, io::Read, sync::Arc, time::Duration};

pub mod brush;
pub mod canvas;
// pub mod drawing_file;
pub mod misc;
pub mod window_config;

// DONE Framework for both dev and user ui elements
// TODO Drawing with single chunk
// TODO Infinite Chunks

/// # Drawing Program
pub struct DrawingProgram<'a> {
    /// for process loop
    running: bool,
    // SDL
    sdl_context: sdl3::Sdl,
    video_subsystem: sdl3::VideoSubsystem,
    sdl_canvas: sdl3::render::Canvas<Window>,
    window: sdl3::video::Window,
    event_pump: sdl3::EventPump,
    texture_creator: &'a sdl3::render::TextureCreator<sdl3::video::WindowContext>,
    // UI
    imgui: Context,
    ui_renderer_backend: Sdl3RendererBackend,
    // Drawing
    drawing_file: DrawingFile<'a>,
    brush: Brush,
}

impl<'a> DrawingProgram<'a> {
    // fn default() -> Self {

    // }

    fn new(
        sdl_context: sdl3::Sdl,
        video_subsystem: VideoSubsystem,
        window: Window,
        mut sdl_canvas: sdl3::render::Canvas<Window>,
        texture_creator: &'a TextureCreator<WindowContext>,
    ) -> Self {
        sdl_canvas.set_draw_color(Color::RGB(0, 255, 255));
        sdl_canvas.clear();
        sdl_canvas.present();

        let mut imgui = Context::create();
        let event_pump = sdl_context.event_pump().unwrap();

        let mut ui_renderer_backend =
            unsafe { Sdl3RendererBackend::init(&mut imgui, &window, &sdl_canvas).unwrap() };

        // Initializing File
        let test_file = DrawingFile::new(&mut sdl_canvas, &texture_creator);
        let brush = Brush::new();

        Self {
            running: false,
            //
            sdl_context,
            video_subsystem,
            texture_creator,
            window,
            sdl_canvas,
            event_pump,
            imgui,
            drawing_file: test_file,
            ui_renderer_backend,
            brush,
        }
    }

    // Starts Drawing Program
    fn start(mut self) {
        self.running = true;
        while self.running {
            self.render();
        }
        self.close();
    }

    /// Per Frame
    fn render(&mut self) {
        subsecond::call(|| {
            for event in self.event_pump.poll_iter() {
                let mut imgui_ate_event = false;
                let event_ll = event.to_ll();
                if event_ll.is_some() {
                    imgui_ate_event = self
                        .ui_renderer_backend
                        .process_event(&mut self.imgui, &event_ll.unwrap());
                }
                let io = self.imgui.io();
                // println!("{}", imgui_ate_event);
                match event {
                    Event::Quit { .. } => {
                        self.running = false;
                    }
                    _ => {
                        // check if the user is interacting with ui
                        if !io.want_capture_mouse() {
                            // that was easier then I thought..
                            self.drawing_file.process_event(&event);
                            self.brush.process_event(&event);
                        };
                    }
                }
            }

            self.sdl_canvas.set_draw_color(Color::RGB(155, 155, 155));
            self.sdl_canvas.clear();
            // CANVAS DRAW
            self.drawing_file.render(&mut self.sdl_canvas);

            if self.brush.contact {
                self.brush.render(&mut self.sdl_canvas);
            }

            // UI DRAW
            self.ui_renderer_backend.new_frame(&mut self.imgui);
            let ui = self.imgui.frame();
            ui.text(format!("FPS: "));
            // Define UI here
            draw_file_ui(ui, &mut self.drawing_file);
            draw_brush_ui(ui, &mut self.brush);
            let pending_ui_frame = self.imgui.render();
            self.ui_renderer_backend
                .render(pending_ui_frame, &self.sdl_canvas);

            self.sdl_canvas.present();
            ::std::thread::sleep(Duration::new(0, 1_000_000_000u32 / 60));
            self.window.gl_swap_window();
        });
    }

    fn close(mut self) {
        println!("Closing..");
        self.ui_renderer_backend.shutdown(&mut self.imgui);
        window_save(&self.window);
    }
}

// Entry point to program
fn main() {
    dioxus_devtools::connect_subsecond();
    let sdl_context = sdl3::init().unwrap();
    let video_subsystem = sdl_context.video().unwrap();

    let mut window = video_subsystem
        .window("Drawing Program", 800, 800)
        .resizable()
        .position_centered()
        .build()
        .unwrap();

    window_load(&mut window);
    let gl_ctx = window.gl_create_context().expect("GL Context Failed");

    window.gl_make_current(&gl_ctx).unwrap();

    let mut sdl_canvas = window.clone().into_canvas();

    let texture_creator = sdl_canvas.texture_creator();

    let mut program = DrawingProgram::new(
        sdl_context,
        video_subsystem,
        window,
        sdl_canvas,
        &texture_creator,
    );
    program.start();
}
