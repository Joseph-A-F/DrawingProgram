use std::io::Write;

use std::{fs::File, io::Read, sync::Arc, time::Duration};

use json::*;

/// Window Config
pub const WINDOW_CONFIG_PATH: &str = "window_config.json";
pub fn window_load(window: &mut sdl3::video::Window) {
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

pub fn window_save(window: &sdl3::video::Window) {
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
