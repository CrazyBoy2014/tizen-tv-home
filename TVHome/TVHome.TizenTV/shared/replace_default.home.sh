#!/bin/sh

mount -o rw,remount /
cp org.tizen.home.service /usr/lib/systemd/user/.
