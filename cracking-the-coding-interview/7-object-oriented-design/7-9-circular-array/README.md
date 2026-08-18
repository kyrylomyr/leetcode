# 7.9 Circular Array

## Solution

The main idea is to not rotate items in the array for real as it's an expensive operation. It is cheaper to keep a virtual internal head index instead and use it to recalculate the real index in the getter and setter.
