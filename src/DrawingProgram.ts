import { Brush } from "./Brush";
import { Layer } from "./Layer";
import { Viewport } from "./Viewport";

export class DrawingProgram {
    // element: HTMLDivElement;
    layer: Layer | undefined; // Just one for now
    brush: Brush | undefined; // Just one for now
    viewport: Viewport;
    // spacer: DPSpacer;
    constructor() {
        // this.element = document.createElement('div');
        // this.element.className = "dp-viewport";
        // document.body.appendChild(this.element);
        this.viewport = new Viewport(this);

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
        this.viewport.element.appendChild(this.layer.element);
        this.viewport.element.scrollTop = (this.layer.element.scrollWidth + window.innerWidth / 2) / 2;
        this.viewport.element.scrollLeft = (this.layer.element.scrollHeight + window.innerHeight / 2) / 2;
    }
}
