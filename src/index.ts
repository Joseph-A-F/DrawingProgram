
/**
 * 800x800 grid of drawing canvas data  
 */
class Chunk {

    element: HTMLCanvasElement;

    x: number;
    y: number;


    constructor(layer: Layer, position: { x: number, y: number }) {

        this.element = document.createElement('canvas');
        this.element.className = "dp-chunk";

        this.element.style.top = `${position.y}px`;
        this.element.style.left = `${position.x}px`;

        this.x = position.x;
        this.y = position.y;

        layer.element.appendChild(this.element);
    }
}

/**
 * 
 */
class Layer {
    dp: DrawingProgram;

    element: HTMLDivElement;
    chunks: Map<{}, Chunk>;

    minX: number = 0;
    minY: number = 0;

    constructor(dp: DrawingProgram) {
        this.dp = dp;
        this.element = document.createElement('div');
        this.element.className = "dp-layer";

        this.chunks = new Map<string, Chunk>;
        this.addNewChunk(0, 0);
    }

    addNewChunk(x: number, y: number) {
        const key = { x, y };
        if (!this.chunks.has(key)) {
            const new_chunk = new Chunk(this, { x, y });
            this.chunks.set(key, new_chunk);
            this.element.appendChild(new_chunk.element);
            this.updateBounds();
        }
    }

    // TODO Reimplement this...
    /**
     * Updates the bounds of the layer to determine the maximum margin size.
     * @returns 
     */
    updateBounds() {

        if (this.chunks.size === 0) return;

        let newMinX = Infinity;
        let newMinY = Infinity;
        let maxX = -Infinity;
        let maxY = -Infinity;

        for (const chunk of this.chunks.values()) {
            if (chunk.x < newMinX) newMinX = chunk.x;
            if (chunk.y < newMinY) newMinY = chunk.y;
            if (chunk.x > maxX) maxX = chunk.x;
            if (chunk.y > maxY) maxY = chunk.y;
        }

        if (this.minX !== newMinX || this.minY !== newMinY) {
            this.dp.element.scrollLeft += (this.minX - newMinX);
            this.dp.element.scrollTop += (this.minY - newMinY);
            this.minX = newMinX;
            this.minY = newMinY;
        }

        const chunkSize = 800;

        this.element.style.setProperty('--min-x', this.minX.toString());
        this.element.style.setProperty('--min-y', this.minY.toString());

        this.element.style.width = `${maxX - this.minX + chunkSize}px`;
        this.element.style.height = `${maxY - this.minY + chunkSize}px`;

        // throw new Error("Method not implemented.");
    }

}

class Viewport {
    element: HTMLDivElement;
    layer: Layer | undefined; // Just one for now
    brush: Brush | undefined;// Just one for now

    constructor() {
        this.element = document.createElement('div');
        this.element.className = "dp-viewport"
        document.body.appendChild(this.element);

    }
}

//
class DrawingProgram {
    // element: HTMLDivElement;
    // layer: Layer | undefined; // Just one for now
    // brush: Brush | undefined;// Just one for now

    // spacer: DPSpacer;
    constructor() {
        // this.element = document.createElement('div');
        // this.element.className = "dp-viewport"
        // document.body.appendChild(this.element);

    }
    load(file_path: string = "") {
        if (file_path !== "") {

        }
        // Default file environment
        // Add Layer Element 
        this.addLayer();
        this.addBrush();


    }

    private addBrush() {
        this.brush = new Brush(this);
    }

    private addLayer() {
        this.layer = new Layer(this);
        this.element.appendChild(this.layer.element);
        this.element.scrollTop = (this.layer.element.scrollWidth + window.innerWidth / 2) / 2;
        this.element.scrollLeft = (this.layer.element.scrollHeight + window.innerHeight / 2) / 2;
    }

}

function viewportToCanvas(viewport: HTMLDivElement, pen_position: { x: number; y: number; }): { x: number; y: number; } {
    let scroll = {
        x: viewport.scrollLeft,
        y: viewport.scrollTop
    };
    return {
        x: pen_position.x + scroll.x,
        y: pen_position.y + scroll.y
    }
}

function canvasToViewport(viewport: HTMLDivElement, pen_position: { x: number; y: number; }): { x: number; y: number; } {
    let scroll = {
        x: viewport.scrollLeft,
        y: viewport.scrollTop
    };
    return {
        x: pen_position.x - scroll.x,
        y: pen_position.y - scroll.y
    }
}

type PressureData = {
    x: number,
    y: number,
    pressure: number
}

class Brush {
    // over entire display frame 
    // - actually maybe not? 
    private preview_frame: HTMLCanvasElement;
    private preview_context: CanvasRenderingContext2D;
    private brush_stroke: PressureData[] = [];

    pen_down: boolean = false;
    viewport: HTMLDivElement;


    constructor(drawing_program: DrawingProgram) {

        this.preview_frame = document.createElement('canvas');
        this.preview_frame.className = "dp-brush-preview";

        this.preview_context = this.preview_frame.getContext('2d') as CanvasRenderingContext2D;

        this.preview_frame.width = window.innerWidth;
        this.preview_frame.height = window.innerHeight;

        // Add it to the document 
        document.body.appendChild(this.preview_frame);
        document.body.addEventListener('resize', this.onWindowResize.bind(this))
        document.body.addEventListener('pointerdown', this.onPointerDown.bind(this));
        document.body.addEventListener('pointermove', this.onPointerMove.bind(this));
        document.body.addEventListener('pointerup', this.onPointerUp.bind(this));

        this.viewport = drawing_program.element;

    }

    private onWindowResize(e: UIEvent) {

        this.preview_frame.width = window.innerWidth;
        this.preview_frame.height = window.innerHeight;

    }
    private onPointerDown(e: PointerEvent) {
        // if (e.pointerType != 'pen') {
        //     // I found you faker
        //     return;
        // }

        this.pen_down = true;

        let pen_position = {
            x: e.x,
            y: e.y,
        }

        pen_position = viewportToCanvas(this.viewport, pen_position);

        let pointer_data: PressureData = {
            x: pen_position.x,
            y: pen_position.y,
            pressure: e.pressure
        };

        console.log(pointer_data);

        this.drawPreview();
        this.brush_stroke.push(pointer_data);

    }



    private onPointerMove(e: PointerEvent) {
        if (e.pointerType != 'pen' || this.pen_down == false) {
            // I found you faker
            return;
        }
        let pen_position = {
            x: e.x,
            y: e.y,
        }

        pen_position = viewportToCanvas(this.viewport, pen_position);

        let pointer_data: PressureData = {
            x: pen_position.x,
            y: pen_position.y,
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
        let pen_position = {
            x: e.x,
            y: e.y,
        }

        pen_position = viewportToCanvas(this.viewport, pen_position);

        let pointer_data: PressureData = {
            x: e.x,
            y: e.y,
            pressure: e.pressure
        };
        this.brush_stroke.push(pointer_data);
        this.drawPreview();
        console.log(pointer_data);


        if (this.preview_frame.hasPointerCapture(e.pointerId)) {
            this.preview_frame.releasePointerCapture(e.pointerId);
        }
        this.brush_stroke = [];
        window.focus();
        this.preview_context.clearRect(0, 0, window.innerWidth, window.innerHeight);
    }

    private drawPreview() {
        this.preview_context.clearRect(0, 0, window.innerWidth, window.innerHeight);
        this.preview_context.fillStyle = "black";
        console.log(this.brush_stroke);
        this.brush_stroke.forEach(point => {
            let relative_position = canvasToViewport(this.viewport, {
                x: point.x,
                y: point.y
            });
            this.preview_context.fillRect(relative_position.x, relative_position.y, point.pressure * 100, point.pressure * 100);
            // this.preview_context.fillRect(point.x, point.y, point.pressure * 100, point.pressure * 100);
        });

        this.preview_context.fillStyle = "clear";
    }
}


let program = new DrawingProgram();
program.load();

// document.body.appendChild(program.element);

console.log(program);
