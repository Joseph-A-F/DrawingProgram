use egui_sdl3::egui_glow::glow;
use json::object;
use sdl3::*;
use sdl3::{event::Event, pixels::Color, video::Window};
use std::io::Write;
use std::{fs::File, io::Read, sync::Arc, time::Duration};

///
/// TODO Framework for both dev and user ui elements 
/// TODO Drawing with single chunk 
/// TODO Infinite Chunks 
/// 


/// Window Config
const WINDOW_CONFIG_PATH: &str = "window_config.json";
fn window_load(window: &mut sdl3::video::Window) {
    if File::open(WINDOW_CONFIG_PATH).is_err() {
        File::create_new(WINDOW_CONFIG_PATH).expect("window_config.txt creation failed.");
        return;
    }

    let mut window_config_file = File::open(WINDOW_CONFIG_PATH).unwrap();
    let mut buf = &mut String::new();

    window_config_file
        .read_to_string(buf)
        .expect("Failed to read to buffer");

    let window_json = json::parse(buf);
    if window_json.is_ok() {
        let window_json_value = window_json.unwrap();

        let x = window_json_value["x"].as_i32().unwrap();
        let y = window_json_value["y"].as_i32().unwrap();

        let width = window_json_value["width"].as_u32().unwrap();
        let height = window_json_value["height"].as_u32().unwrap();

        window.set_position(
            sdl3::video::WindowPos::Positioned(x),
            sdl3::video::WindowPos::Positioned(y),
        );
        window.set_size(width, height);
        return;
    } else {
        window.set_position(
            sdl3::video::WindowPos::Centered,
            sdl3::video::WindowPos::Centered,
        );
    }
    println!("window read failed.");
}

fn window_save(window: &sdl3::video::Window) {
    let (x, y) = window.position();
    let (width, height) = window.size();

    let mut window_config_object = json::object! {
        x:x,
        y:y,
        width:width,
        height:height
    };

    let buffer = json::stringify(window_config_object);
    let mut window_file_out = File::create(WINDOW_CONFIG_PATH).unwrap();
    std::write!(window_file_out, "{}", buffer);
    println!("saving window_config {}", buffer);
}

/// # Drawing Program
///
pub struct DrawingProgram {
    /// for process loop
    running: bool,
    // SDL
    sdl_context: sdl3::Sdl,
    video_subsystem: sdl3::VideoSubsystem,
    sdl_canvas: sdl3::render::Canvas<Window>,
    window: sdl3::video::Window,
    event_pump: sdl3::EventPump,
    // UI
    egui: egui_sdl3::EguiGlow,
    // Drawing Canvas
    // Persistent Configuration State
}

impl DrawingProgram {
    fn default() -> Self {
        let sdl_context = sdl3::init().unwrap();
        let video_subsystem = sdl_context.video().unwrap();

        let mut window = video_subsystem
            .window("Drawing Program Rs", 800, 800)
            .resizable()
            .position_centered()
            .build()
            .unwrap();

        window_load(&mut window);
        let gl_ctx = window.gl_create_context().expect("GL Context Failed");

        window.gl_make_current(&gl_ctx).unwrap();

        let glow_ctx = Arc::new(unsafe {
            glow::Context::from_loader_function(|name| {
                video_subsystem
                    .gl_get_proc_address(name)
                    .map_or(std::ptr::null(), |v| v as *const _)
            })
        });

        let mut sdl_canvas = window.clone().into_canvas();

        sdl_canvas.set_draw_color(Color::RGB(0, 255, 255));
        sdl_canvas.clear();
        sdl_canvas.present();

        let event_pump = sdl_context.event_pump().unwrap();

        let egui = egui_sdl3::EguiGlow::new(&window, glow_ctx, None, false);

        Self {
            running: false,
            //
            egui,
            sdl_context,
            video_subsystem,
            window,
            sdl_canvas,
            event_pump,
        }
    }

    // Starts Drawing Program
    fn start(&mut self) {
        self.running = true;
        while self.running {
            self.render();
        }
        self.close();
    }

    /// Per Frame
    fn render(&mut self) {
        subsecond::call(|| {
            self.sdl_canvas.set_draw_color(Color::RGB(0, 0, 0));
            self.sdl_canvas.clear();
            for event in self.event_pump.poll_iter() {
                match event {
                    Event::Quit { .. } => {
                        self.running = false;
                    }
                    _ => {}
                }
            }
            self.sdl_canvas.present();
            ::std::thread::sleep(Duration::new(0, 1_000_000_000u32 / 60));
        });
    }

    fn close(&self) {
        println!("Closing..");
        window_save(&self.window);
    }
}

fn main() {
    dioxus_devtools::connect_subsecond();
    let mut program = DrawingProgram::default();
    program.start();
}
