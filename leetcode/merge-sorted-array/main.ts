// O(M+N)
function merge(nums1: number[], m: number, nums2: number[], n: number): void {
  let i1 = m - 1;
  let j1 = m + n - 1;
  let i2 = n - 1;

  while (i1 >= 0 || i2 >= 0) {
    if (i2 < 0 || nums1[i1] > nums2[i2]) {
      nums1[j1--] = nums1[i1--];
    } else {
      nums1[j1--] = nums2[i2--];
    }
  }
}
