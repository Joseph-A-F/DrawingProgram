import type { DrawingProgram } from "./DrawingProgram";
import { Layer } from "./Layer";

export class Viewport {
    dp: DrawingProgram;
    element: HTMLDivElement;
    layer: Layer | undefined; // Just one for now
    zoom: Number = 1.0;

    constructor(dp: DrawingProgram) {
        this.dp = dp;
        this.element = document.createElement('div');
        this.element.className = "dp-viewport";
        document.body.appendChild(this.element);
        // document.body.addEventListener("keydown",=>)
    }


    public addLayer() {
        this.layer = new Layer(this.dp);
        this.element.appendChild(this.layer.element);
        this.element.scrollTop = (this.layer.element.scrollWidth + window.innerWidth / 2) / 2;
        this.element.scrollLeft = (this.layer.element.scrollHeight + window.innerHeight / 2) / 2;
    }


    viewportToCanvas(pen_position: { x: number; y: number; }): { x: number; y: number; } {
        let scroll = {
            x: this.element.scrollLeft,
            y: this.element.scrollTop
        };
        return {
            x: pen_position.x + scroll.x,
            y: pen_position.y + scroll.y
        };
    }

    canvasToViewport(pen_position: { x: number; y: number; }): { x: number; y: number; } {
        let scroll = {
            x: this.element.scrollLeft,
            y: this.element.scrollTop
        };
        return {
            x: pen_position.x - scroll.x,
            y: pen_position.y - scroll.y
        };
    }
}

// export function viewportToCanvas(viewport: HTMLDivElement, pen_position: { x: number; y: number; }): { x: number; y: number; } {
//     let scroll = {
//         x: viewport.scrollLeft,
//         y: viewport.scrollTop
//     };
//     return {
//         x: pen_position.x + scroll.x,
//         y: pen_position.y + scroll.y
//     }
// }

// export function canvasToViewport(viewport: HTMLDivElement, pen_position: { x: number; y: number; }): { x: number; y: number; } {
//     let scroll = {
//         x: viewport.scrollLeft,
//         y: viewport.scrollTop
//     };
//     return {
//         x: pen_position.x - scroll.x,
//         y: pen_position.y - scroll.y
//     }
// }