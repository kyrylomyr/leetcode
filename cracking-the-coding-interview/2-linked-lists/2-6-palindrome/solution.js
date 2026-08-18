const isPalindrome = (head) => {
    if (!head) {
        return head;
    }

    if (!head.next) {
        return true;
    }

    let fast = head;
    let slow = head;
    let stack = [];

    while (fast && fast.next) {
        stack.push(slow);
        slow = slow.next;
        fast = fast.next.next;
    }

    // Odd number of characters
    if (fast) {
        slow = slow.next;
    }

    while (slow) {
        const top = stack.pop();
        if (top.data !== slow.data) {
            return false;
        }

        slow = slow.next;
    }

    return true;
}

exports.isPalindrome = isPalindrome;
