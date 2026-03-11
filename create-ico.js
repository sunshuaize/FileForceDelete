const sharp = require('sharp');
const fs = require('fs');
const path = require('path');

const svgPath = path.join(__dirname, 'icon.svg');
const pngPath = path.join(__dirname, 'icon.png');
const icoPath = path.join(__dirname, 'icon.ico');

async function convert() {
  const svg = fs.readFileSync(svgPath);
  
  // Generate PNG at multiple sizes
  const sizes = [16, 32, 48, 64, 128, 256];
  const pngBuffers = await Promise.all(
    sizes.map(size => sharp(svg).resize(size, size).png().toBuffer())
  );
  
  // Create ICO file manually
  // ICO header: 6 bytes
  // ICO directory: 16 bytes per image
  // Image data: PNG data
  
  const numImages = sizes.length;
  const headerSize = 6;
  const dirEntrySize = 16;
  const dirSize = dirEntrySize * numImages;
  
  // Calculate offsets
  let offset = headerSize + dirSize;
  const offsets = [];
  for (const buf of pngBuffers) {
    offsets.push(offset);
    offset += buf.length;
  }
  
  // Total size
  const totalSize = offset;
  const ico = Buffer.alloc(totalSize);
  
  // ICO header
  ico.writeUInt16LE(0, 0);      // Reserved
  ico.writeUInt16LE(1, 2);      // Type (1 = ICO)
  ico.writeUInt16LE(numImages, 4); // Number of images
  
  // Write directory entries
  for (let i = 0; i < numImages; i++) {
    const size = sizes[i];
    const buf = pngBuffers[i];
    const entryOffset = headerSize + i * dirEntrySize;
    
    ico.writeUInt8(size === 256 ? 0 : size, entryOffset);     // Width
    ico.writeUInt8(size === 256 ? 0 : size, entryOffset + 1); // Height
    ico.writeUInt8(0, entryOffset + 2);                      // Color palette
    ico.writeUInt8(0, entryOffset + 3);                      // Reserved
    ico.writeUInt16LE(1, entryOffset + 4);                   // Color planes
    ico.writeUInt16LE(32, entryOffset + 6);                  // Bits per pixel
    ico.writeUInt32LE(buf.length, entryOffset + 8);          // Size of image data
    ico.writeUInt32LE(offsets[i], entryOffset + 12);         // Offset to image data
  }
  
  // Write image data
  for (let i = 0; i < numImages; i++) {
    pngBuffers[i].copy(ico, offsets[i]);
  }
  
  fs.writeFileSync(icoPath, ico);
  console.log('ICO created:', icoPath);
}

convert().catch(console.error);
