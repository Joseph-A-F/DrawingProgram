import { DrawingProgram } from "./DrawingProgram";

// /**
//  * 800x800 grid of drawing canvas data  
//  */
// class Chunk {
//     element: HTMLCanvasElement;
//     x: number;
//     y: number;

//     constructor(layer: Layer, position: { x: number, y: number }) {
//         this.element = document.createElement('canvas');
//         this.element.className = "dp-chunk";

//         this.element.style.top = `${position.y}px`;
//         this.element.style.left = `${position.x}px`;

//         this.x = position.x;
//         this.y = position.y;


//         layer.element.appendChild(this.element);
//     }
// }


// export class Layer {
//     dp: DrawingProgram;

//     element: HTMLDivElement;
//     chunks: Map<{}, Chunk>;

//     minX: number = 0;
//     minY: number = 0;

//     constructor(dp: DrawingProgram) {
//         this.dp = dp;
//         this.element = document.createElement('div');
//         this.element.className = "dp-layer";

//         this.chunks = new Map<string, Chunk>;
//         this.addNewChunk(0, 0);
//     }

//     addNewChunk(x: number, y: number) {
//         const key = { x, y };
//         if (!this.chunks.has(key)) {
//             const new_chunk = new Chunk(this, { x, y });
//             this.chunks.set(key, new_chunk);
//             this.element.appendChild(new_chunk.element);
//             this.updateBounds();
//         }
//     }

//     // TODO Reimplement this...
//     /**
//      * Updates the bounds of the layer to determine the maximum margin size.
//      * @returns 
//      */
//     updateBounds() {

//         if (this.chunks.size === 0) return;

//         let newMinX = Infinity;
//         let newMinY = Infinity;
//         let maxX = -Infinity;
//         let maxY = -Infinity;

//         for (const chunk of this.chunks.values()) {
//             if (chunk.x < newMinX) newMinX = chunk.x;
//             if (chunk.y < newMinY) newMinY = chunk.y;
//             if (chunk.x > maxX) maxX = chunk.x;
//             if (chunk.y > maxY) maxY = chunk.y;
//         }

//         if (this.minX !== newMinX || this.minY !== newMinY) {
//             this.dp.element.scrollLeft += (this.minX - newMinX);
//             this.dp.element.scrollTop += (this.minY - newMinY);
//             this.minX = newMinX;
//             this.minY = newMinY;
//         }

//         const chunkSize = 800;

//         this.element.style.setProperty('--min-x', this.minX.toString());
//         this.element.style.setProperty('--min-y', this.minY.toString());

//         this.element.style.width = `${maxX - this.minX + chunkSize}px`;
//         this.element.style.height = `${maxY - this.minY + chunkSize}px`;

//         // throw new Error("Method not implemented.");
//     }

// }

let program = new DrawingProgram();
program.load();

// document.body.appendChild(program.element);

console.log(program);
