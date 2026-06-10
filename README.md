# First Person Movement System

A simple first-person controller built in Unity using the **New Input System**.

---

## Overview

This system provides a customizable first-person movement controller with support for sprinting, jumping, and crouching.

---

## Features

- Fully working first-person movement (walk / sprint / crouch)
- Jump system with adjustable force
- State-based movement speed control
- Optional movement restrictions (sprint / jump / crouch toggles)
- Air control blocking option
- Pre-configured Input Actions map included

---

## Input System

- All input actions are already connected in the provided Input Map
- No manual rebinding required for basic setup

---

## Audio System

The system supports customizable audio feedback for movement actions.

- Footsteps, jump, and other actions support multiple audio clips
- Random clip selection per action
- Adjustable pitch and volume variation ranges (Inspector-based)
- AudioSource must be assigned manually in the Inspector
- Audio clips must be added and configured by the user

---

## Configuration

All key parameters are exposed in the Inspector:

- Movement speeds (walk / sprint / crouch)
- Jump force
- State-based restrictions
- Enable/disable movement abilities
- Air control settings
- Audio variation settings (volume / pitch ranges)
