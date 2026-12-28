import { expect, test } from 'vitest';
import type { Lesson } from './api';
import { classList, count, initials, list } from './format';
import { placeLessons } from './pages/Schedule';

test('texts', () => {
  expect(count(1, 'person', 'people')).toBe('1 person');
  expect(count(0, 'class', 'classes')).toBe('0 classes');
  expect(list(['A', 'B', 'C'])).toBe('A, B and C');
  expect(classList(['Class A', 'Class B'])).toBe('Classes A and B');
  expect(classList(['Class A', 'Beginners'])).toBe('Class A and Beginners');
  expect(classList([])).toBe('No class yet');
  expect(initials('Fatima Zahra Alami')).toBe('FA');
  expect(initials('Fatima')).toBe('F');
});

test('lessons at the same time are next to each other', () => {
  const lesson = (id: string, startTime: string, endTime: string) => ({ id, startTime, endTime }) as Lesson;
  const placed = placeLessons([
    lesson('after', '10:00:00', '11:00:00'),
    lesson('first', '08:00:00', '10:00:00'),
    lesson('second', '09:00:00', '10:00:00'),
  ]);
  expect(placed.map(({ lesson: { id }, lane, lanes }) => [id, lane, lanes])).toEqual([
    ['first', 0, 2],
    ['second', 1, 2],
    ['after', 0, 1],
  ]);
});
