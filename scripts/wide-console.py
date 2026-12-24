import errno
import fcntl
import os
import pty
import struct
import subprocess
import sys
import termios
master, slave = pty.openpty()
fcntl.ioctl(slave, termios.TIOCSWINSZ, struct.pack("HHHH", 24, 4096, 0, 0))
env = dict(os.environ, NO_COLOR="1", TERM="dumb")
with subprocess.Popen(sys.argv[1:], stdin=subprocess.DEVNULL, stdout=slave, env=env) as child:
    os.close(slave)
    try:
        while True:
            try:
                data = os.read(master, 65536)
            except OSError as error:
                if error.errno != errno.EIO:
                    raise
                break
            if not data:
                break
            sys.stdout.buffer.write(data)
    finally:
        os.close(master)
    sys.exit(child.wait())
