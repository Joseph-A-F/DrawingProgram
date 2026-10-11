import { Layer } from "./Layer";

/**
 * 800x800 grid of drawing canvas data
 */
export class Chunk {

    element: HTMLCanvasElement;

    x: number;
    y: number;


    constructor(layer: Layer, position: { x: number; y: number; }) {

        this.element = document.createElement('canvas');
        this.element.className = "dp-chunk";

        this.element.style.top = `${position.y}px`;
        this.element.style.left = `${position.x}px`;

        this.x = position.x;
        this.y = position.y;

        layer.element.appendChild(this.element);
    }
}
