import type { DrawingProgram } from "./DrawingProgram";
import type { Layer } from "./Layer";
import type { Viewport } from "./Viewport";

type PressureData = {
    x: number;
    y: number;
    pressure: number;
};

export class Brush {
    // over entire display frame 
    private preview_frame: HTMLCanvasElement;
    private preview_context: CanvasRenderingContext2D;
    private brush_stroke: PressureData[] = [];
    pen_down: boolean = false;
    drawing_layer: Layer | undefined;
    viewport: Viewport;

    constructor(drawing_program: DrawingProgram) {
        this.preview_frame = document.createElement('canvas');
        this.preview_frame.className = "dp-brush-preview";

        this.preview_context = this.preview_frame.getContext('2d') as CanvasRenderingContext2D;

        // Add it to the document 
        document.body.appendChild(this.preview_frame);

        document.body.addEventListener('pointerdown', this.onPointerDown.bind(this));
        document.body.addEventListener('pointermove', this.onPointerMove.bind(this));
        document.body.addEventListener('pointerup', this.onPointerUp.bind(this));

        // document.body.addEventListener('mousedown', this.onMouseDown.bind(this));
        // document.body.addEventListener('mousemove', this.onMouseMove.bind(this));
        // document.body.addEventListener('mouseup', this.onMouseUp.bind(this));
        this.preview_frame.addEventListener('resize',this.onResize.bind(this));

        this.drawing_layer = drawing_program.layer;
        this.viewport = drawing_program.viewport;
        this.preview_frame.width = window.innerWidth;
        this.preview_frame.height = window.innerHeight;
    }

    private onResize(){
        this.preview_frame.width = window.innerWidth;
        this.preview_frame.height = window.innerHeight;
    }

    // private onMouseDown(e: MouseEvent){
    //     this.pen_down = true;
    //     let point_to_canvas = this.viewport.viewportToCanvas({x:e.x,y:e.y})
    //     let pointer_data: PressureData = {
    //         x: point_to_canvas.x,
    //         y: point_to_canvas.y,
    //         pressure: 1.0
    //     };
    //     this.brush_stroke.push(pointer_data);
    //     this.drawPreview();
    //     console.log("down");
    // }
    
    // private onMouseMove(e: MouseEvent){
    //     if (this.pen_down == false) {
    //         // I found you faker
    //         return;
    //     }
    //     let point_to_canvas = this.viewport.viewportToCanvas({x:e.x,y:e.y})
    //     let pointer_data: PressureData = {
    //         x: point_to_canvas.x,
    //         y: point_to_canvas.y,
    //         pressure: 1.0
    //     };
    //     this.brush_stroke.push(pointer_data);
    //     this.drawPreview();
    //     console.log("move");
        
    // }
    
    // private onMouseUp(e: MouseEvent){
    //     // if (this.pen_down == false && e.type == "") {
    //     //     // I found you faker
    //     //     return;
    //     // }
    //     this.pen_down = false;
    //     let point_to_canvas = this.viewport.viewportToCanvas({x:e.x,y:e.y})
    //     let pointer_data: PressureData = {
    //         x: point_to_canvas.x,
    //         y: point_to_canvas.y,
    //         pressure: 1.0
    //     };
    //     this.brush_stroke.push(pointer_data);
    //     this.drawPreview();
    //     this.brush_stroke = [];
    //     console.log("up");
    //     this.preview_context.clearRect(0, 0, window.innerWidth, window.innerHeight);
    // }

    private onPointerDown(e: PointerEvent) {
        // if (e.pointerType != 'pen') {
        //     // I found you faker
        //     return;
        // }
        this.pen_down = true;
        let point_to_canvas = this.viewport.viewportToCanvas({x:e.x,y:e.y})
        let pointer_data: PressureData = {
            x: point_to_canvas.x,
            y: point_to_canvas.y,
            pressure: e.pressure
        };
        this.brush_stroke.push(pointer_data);
        console.log(pointer_data);
        this.drawPreview();
        // this.preview_context.clearRect(0, 0, window.innerWidth, window.innerHeight);
        
    }
    
    
    private onPointerMove(e: PointerEvent) {
        if (this.pen_down == false) {
            // I found you faker
            return;
        }
        let point_to_canvas = this.viewport.viewportToCanvas({x:e.x,y:e.y})
        let pointer_data: PressureData = {
            x: point_to_canvas.x,
            y: point_to_canvas.y,
            pressure: e.pressure
        };
        this.brush_stroke.push(pointer_data);
        this.drawPreview();
        console.log(pointer_data);


    }

    private onPointerUp(e: PointerEvent) {
        // if (e.pointerType != 'pen') {
        //     // I found you faker
        //     return;
        // }

        this.pen_down = false;
        let point_to_canvas = this.viewport.viewportToCanvas({x:e.x,y:e.y})
        let pointer_data: PressureData = {
            x: point_to_canvas.x,
            y: point_to_canvas.y,
            pressure: e.pressure
        };
        
        this.drawPreview();
        console.log(pointer_data);
        this.brush_stroke = [];

        if (this.preview_frame.hasPointerCapture(e.pointerId)) {
            this.preview_frame.releasePointerCapture(e.pointerId);
        }
        window.focus();
        this.preview_context.clearRect(0, 0, window.innerWidth, window.innerHeight);
    }

    private drawPreview() {
        this.preview_context.clearRect(0, 0, window.innerWidth, window.innerHeight);
        this.preview_context.fillStyle = "black";
        console.log(this.brush_stroke);
        this.brush_stroke.forEach(point => {
            let relative_position = this.viewport.canvasToViewport({
                x: point.x,
                y: point.y
            });
            this.preview_context.fillRect(relative_position.x, relative_position.y, point.pressure * 100, point.pressure * 100);
            // this.preview_context.fillRect(point.x, point.y, point.pressure * 100, point.pressure * 100);
        });

        this.preview_context.fillStyle = "clear";
    }
}
