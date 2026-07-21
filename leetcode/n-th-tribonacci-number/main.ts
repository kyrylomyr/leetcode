function tribonacci(n: number): number {
  switch (n) {
    case 0:
      return 0;
    case 1:
      return 1;
    case 2:
      return 1;
  }

  type Node = { value: number; next?: Node };

  let head: Node = { value: 0, next: { value: 1, next: { value: 1 } } };

  let i = 3;
  while (i <= n) {
    const node: Node = {
      value: head.value + head.next!.value + head.next!.next!.value,
    };

    head.next!.next!.next = node;
    head = head.next!;

    i++;
  }

  return head.next!.next!.value;
}

const answer = tribonacci(4);
console.info(answer);
