// O(N)
function isPalindrome(s: string): boolean {
  const isAlphaNumeric = (code: number): boolean =>
    (code >= 48 && code <= 57) || (code >= 97 && code <= 122);

  let i = -1;
  let j = s.length;

  while (i < j) {
    let ic;
    do {
      i++;
      ic = s.charAt(i).toLowerCase().charCodeAt(0);
    } while (i < j && !isAlphaNumeric(ic));

    let jc;
    do {
      j--;
      jc = s.charAt(j).toLowerCase().charCodeAt(0);
    } while (i < j && !isAlphaNumeric(jc));

    if (i < j && ic !== jc) {
      return false;
    }
  }

  return true;
}
