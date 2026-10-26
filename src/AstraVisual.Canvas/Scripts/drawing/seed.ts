/** A roughjs seed worked out from a component's id, so the component wobbles the same way on every paint. */
export function seedOf(id: string): number {
  let hash = 0;
  for (const character of id) hash = (Math.imul(hash, 31) + (character.codePointAt(0) ?? 0)) | 0;
  // roughjs treats 0 as no seed and picks a random one, so the range starts at 1.
  return ((hash >>> 0) % 2147483646) + 1;
}
