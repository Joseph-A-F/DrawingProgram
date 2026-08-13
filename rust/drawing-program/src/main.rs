use crate::drawing_canvas::DrawingCanvas;
use crate::drawing_file::DrawingFile;
pub(crate) use crate::window_config::*;
use dear_imgui_rs::Context;
use dear_imgui_sdl3::Sdl3RendererBackend;
use sdl3::keyboard::Scancode::Cancel;
use sdl3::{event::Event, pixels::Color, video::Window};
use std::io::Write;
use std::{fs::File, io::Read, sync::Arc, time::Duration};

mod drawing_canvas;
mod drawing_file;
mod window_config;

// TODO Framework for both dev and user ui elements
// TODO Drawing with single chunk
// TODO Infinite Chunks

/// # Drawing Program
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
    imgui: Context,
    // Drawing Canvas
    drawing_file: DrawingFile,
    ui_renderer_backend: Sdl3RendererBackend,
}

impl DrawingProgram {
    fn default() -> Self {
        let sdl_context = sdl3::init().unwrap();
        let video_subsystem = sdl_context.video().unwrap();

        let mut imgui = Context::create();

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

        sdl_canvas.set_draw_color(Color::RGB(0, 255, 255));
        sdl_canvas.clear();
        sdl_canvas.present();

        let event_pump = sdl_context.event_pump().unwrap();

        let test_file = DrawingFile::default();
        let mut ui_renderer_backend =
            unsafe { Sdl3RendererBackend::init(&mut imgui, &window, &sdl_canvas).unwrap() };
        Self {
            running: false,
            //
            sdl_context,
            video_subsystem,
            window,
            sdl_canvas,
            event_pump,
            imgui,
            drawing_file: test_file,
            ui_renderer_backend,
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
            for event in self.event_pump.poll_iter() {
                let event_ll = event.to_ll();
                if event_ll.is_some() {
                    let _ = self
                        .ui_renderer_backend
                        .process_event(&mut self.imgui, &event_ll.unwrap());
                }
                match event {
                    Event::Quit { .. } => {
                        self.running = false;
                    }
                    _ => {}
                }
            }

            self.sdl_canvas.set_draw_color(Color::RGB(155, 155, 155));
            self.sdl_canvas.clear();

            // UI DRAW
            self.ui_renderer_backend.new_frame(&mut self.imgui);
            let ui = self.imgui.frame();
            // Define UI here
            draw_file_ui(ui, &mut self.drawing_file);
            let pending_ui_frame = self.imgui.render();
            self.ui_renderer_backend
                .render(pending_ui_frame, &self.sdl_canvas);

            self.sdl_canvas.present();
            ::std::thread::sleep(Duration::new(0, 1_000_000_000u32 / 60));
            self.window.gl_swap_window();
        });
    }

    fn close(&mut self) {
        println!("Closing..");

        window_save(&self.window);
    }
}

/// .Function to draw window for file information
fn draw_file_ui(ui: &mut dear_imgui_rs::Ui, file: &mut DrawingFile) {
    let window = ui
        .window(file.name.clone())
        .size([100.0, 100.0], dear_imgui_rs::Condition::FirstUseEver)
        .build(|| {
            ui.text(format!(
                "position: {},{}",
                file.position[0], file.position[1]
            ));
            // ui.color_picker4("label", &mut file.color);
            // ui.text(format!("path: {}", file.path));
            ui.text(format!("zoom: {}", file.zoom));
            ui.separator();
            // ui.text("Layers");
            // ui.text(" .....");
            // ui.group(|| {
            //     for (index, layer) in file.layers.iter().enumerate() {
            //         // ui.separator();
            //         // if ui
            //         //     .tree_node_config(format!("Layer {}", index))
            //         //     .opened(true, dear_imgui_rs::Condition::FirstUseEver)
            //         //     .push()
            //         //     .is_some()
            //         // {
            //         //     if layer.selected {}
            //         //     ui.text("text");
            //         // };
            //         ui.button_config(format!("Layer {}", index)).build();
            //     }
            // });
            ui.list_box_config("Layers").build(ui, || {
                for (index, layer) in file.layers.iter_mut().enumerate() {
                    // ui.separator();
                    // if ui
                    //     .tree_node_config(format!("Layer {}", index))
                    //     .opened(true, dear_imgui_rs::Condition::FirstUseEver)
                    //     .push()
                    //     .is_some()
                    // {
                    //     if layer.selected {}
                    //     ui.text("text");
                    // };
                    // println!("{}", layer.selected);
                    let layer_selector = ui
                        .selectable_config(format!("Layer {}", index))
                        .selected(layer.selected);
                    if layer_selector.build() {
                        layer.selected = !layer.selected;
                        // println!("{}", layer.selected);
                    }
                }
            })
        });
}

// Entry point to program
fn main() {
    dioxus_devtools::connect_subsecond();
    let mut program = DrawingProgram::default();
    program.start();
}
