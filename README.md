# 6G7V0008 Algorithms & Data Structures: WayPoints 

For formatting reference: https://docs.github.com/en/get-started/writing-on-github/getting-started-with-writing-and-formatting-on-github/basic-writing-and-formatting-syntax

## Overview

Backend application which reads UK WayPoints from a CSV file, stores them in an array and uses a linked list to manage routes of collective WayPoints

## Classes 

- **WayPoint**: Represents a single WayPoint 
- **WayPointArray**: Stores all WayPoints loaded from the CSV in an array
- **RouteNode**: Represents a node in the linked list which holds a WayPoint and points to the next node
- **Route**: Represents a route as a linked list of WayPoints
- **Program**: Loads the CSV and runs tests demonstrating each Route method

## Design

- I used Java style getters/setters (e.g. getName()) throughout instead of C# properties because I'm more confident in Java syntax. I kept this consistent across all my classes
- Route class is a custom linked list based on the Week 5 lab and supplementary slides, rather than a built in LinkedList
- Used a no argument constructor to create a temporary list inside removeWayPoint method 
- Tests use real WayPoints loaded from the CSV file