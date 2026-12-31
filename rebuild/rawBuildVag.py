# -*- coding: utf-8 -*-

""" #+begin_org
* ~[Summary]~ :: rawBuildVag --- a guest (a KVM VM) of =rawBuildGuest.cs=: its leaf (a public bro_, e.g.
  =bxObjects/bro_rawBisos/bro_sysChar_guest_freshDebian13=), its numbered instances (one Vagrantfile each,
  vagrant-libvirt on =qemu:///system=), and the steps around the ssh steps of =rawBuildSsh=: =create=, =up=,
  =halt=, =destroy=. A guest, once up, is a box: the ssh steps reach it as its Debian install account
  (vagrant). AI-WorkPlan.org 3.6.
#+end_org """

####+BEGIN: b:py3:cs:file/dblockControls :classification "cs-u"
""" #+begin_org
* [[elisp:(org-cycle)][| /Control Parameters Of This File/ |]] :: dblk ctrls classifications=cs-u
#+end_org """
####+END:

####+BEGIN: b:prog:file/proclamations :outLevel 1
""" #+begin_org
* *[[elisp:(org-cycle)][| Proclamations |]]* :: Libre-Halaal Software --- Part Of BISOS ---  Poly-COMEEGA Format.
** This is Libre-Halaal Software. © Neda Communications, Inc. Subject to AGPL.
** It is part of BISOS (ByStar Internet Services OS)
#+end_org """
####+END:

import typing
import datetime
import pathlib
import re
import socket
import subprocess
import time

from bisos import b
from bisos.b import b_io

import rawBuildSsh
import rawBuildVerify


###############################################################################
# The guest leaf --- a directory of file params, in the shape of a sysChar BPO:
#   sysChar/sysInfo.fps   distro, distroType
#   sysChar/virtSpec.fps  virtType, sizing, vagBaseBox
#   self/guest.fps        guestName, abode, debInstAcct
# Read only: a bro_ is often an anon (read-only) clone. Nothing is written in it.
###############################################################################

broRawBisos = pathlib.Path("/bisos/git/bxRepos/bxObjects/bro_rawBisos")

# --freshDeb to its guest leaf, as containerPathObtain for containers.
freshDebGuests = {
    "13": broRawBisos / "bro_sysChar_guest_freshDebian13",
}

# The instances: /bisos/var/rawBuild/guests/<guestName>/<N>/Vagrantfile (and vagrant's .vagrant/).
guestsBase = rawBuildVerify.resultsBase / "guests"

# sizing -> (memory MiB, cpus), as sysCharGuestMaterialize.sh setVmParamsBasedOnSizing.
sizingTable = {
    "minimal": (512, 1),
    "small":   (1024, 1),
    "medium":  (2048, 2),
    "large":   (4096, 2),
}

libvirtUri = "qemu:///system"

_leafParams = (
    ("self/guest.fps", "guestName"),
    ("self/guest.fps", "abode"),
    ("self/guest.fps", "debInstAcct"),
    ("sysChar/sysInfo.fps", "distro"),
    ("sysChar/sysInfo.fps", "distroType"),
    ("sysChar/virtSpec.fps", "virtType"),
    ("sysChar/virtSpec.fps", "sizing"),
    ("sysChar/virtSpec.fps", "vagBaseBox"),
)


def guestLeaf(guest: str | None, freshDeb: str | None) -> pathlib.Path | None:
    """--guest (a leaf's path) wins; else --freshDeb through freshDebGuests. None after a usage error."""
    if guest:
        leaf = pathlib.Path(guest)
    else:
        leaf = freshDebGuests.get(freshDeb or "13")
        if leaf is None:
            b_io.eh.problem_usageError(f"no guest leaf for freshDeb={freshDeb}; known: {list(freshDebGuests)}")
            return None
    if not (leaf / "self/guest.fps").is_dir():
        b_io.eh.problem_usageError(f"{leaf} is not a guest leaf (no self/guest.fps)")
        return None
    return leaf


class GuestSpec:
    """A guest leaf's parameters."""

    def __init__(self, leaf: pathlib.Path):
        self.leaf = leaf
        self.pars = {name: b.fp.FileParamValueReadFrom(parRoot=str(leaf / fps), parName=name)
                     for fps, name in _leafParams}
        self.guestName = self.pars["guestName"]
        self.vagBaseBox = self.pars["vagBaseBox"]

    def problems(self) -> list[str]:
        problems = [f"{self.leaf}: no {name}" for name, value in self.pars.items() if not value]
        if self.pars["sizing"] and self.pars["sizing"] not in sizingTable:
            problems.append(f"{self.leaf}: sizing {self.pars['sizing']} is none of {list(sizingTable)}")
        if self.pars["abode"] and self.pars["abode"] != "Auto":
            problems.append(f"{self.leaf}: abode {self.pars['abode']}: only Auto (NAT) for now")
        return problems

    def memoryCpus(self) -> tuple[int, int]:
        return sizingTable[self.pars["sizing"]]


###############################################################################
# Instances --- numbered from 1, all kept: a create never replaces an earlier one.
###############################################################################

def instancesDir(spec: GuestSpec) -> pathlib.Path:
    return guestsBase / spec.guestName


def instances(spec: GuestSpec) -> list[int]:
    base = instancesDir(spec)
    if not base.is_dir():
        return []
    return sorted(int(each.name) for each in base.iterdir() if each.is_dir() and each.name.isdigit())


def instanceName(spec: GuestSpec, instance: int) -> str:
    return f"{spec.guestName}-{instance}"


def vagrantfileStr(spec: GuestSpec, instance: int) -> str:
    """The instance's Vagrantfile. The box's own Vagrantfile, merged under it, brings UEFI (q35, the OVMF
    loader, the scsi disk) --- bro_vagrantDebianBaseBoxes Vagrantfile-uefi.template."""
    name = instanceName(spec, instance)
    memory, cpus = spec.memoryCpus()
    dateTag = datetime.datetime.now().strftime("%Y-%m-%dT%H:%M:%S")
    return f"""\
# -*- mode: ruby -*-
# Vagrantfile of the guest instance {name} --- generated by rawBuildGuest.cs (rawBuildVag.py)
# on {socket.gethostname()} at {dateTag}. Do not hand edit.
# The guest leaf: {spec.leaf}

Vagrant.configure("2") do |config|
  config.vm.define "{name}" do |guest|
    guest.vm.box = "{spec.vagBaseBox}"
    guest.vm.hostname = "{name.lower()}"
    guest.vm.synced_folder ".", "/vagrant", disabled: true
    guest.vm.provider :libvirt do |libvirt|
      libvirt.driver = "kvm"
      libvirt.uri = "{libvirtUri}"
      libvirt.default_prefix = ""
      libvirt.memory = {memory}
      libvirt.cpus = {cpus}
    end
  end
end
"""


def _virsh(*args: str) -> tuple[int, str]:
    try:
        p = subprocess.run(["virsh", "-c", libvirtUri, *args], capture_output=True, text=True, timeout=60, check=False)
    except (OSError, subprocess.TimeoutExpired) as e:
        return (-1, str(e))
    return (p.returncode, p.stdout.strip())


def instanceDomain(spec: GuestSpec, instance: int) -> str | None:
    """The libvirt domain's UUID, from vagrant's record in the instance directory; None when there is none."""
    idFile = instancesDir(spec) / str(instance) / ".vagrant/machines" / instanceName(spec, instance) / "libvirt/id"
    if not idFile.is_file():
        return None
    return idFile.read_text().strip() or None


def domainName(uuid: str) -> str | None:
    rc, out = _virsh("domname", uuid)
    return out if rc == 0 and out else None


def domainState(uuid: str) -> str | None:
    """running, shut off, ...; None when libvirt has no such domain."""
    rc, out = _virsh("domstate", uuid)
    return out if rc == 0 and out else None


def domainAddress(uuid: str) -> str | None:
    """The domain's IPv4 address, from the DHCP lease of its (vagrant-libvirt management) network."""
    rc, out = _virsh("domifaddr", uuid, "--source", "lease")
    if rc != 0:
        return None
    found = re.search(r"ipv4\s+([0-9.]+)/", out)
    return found.group(1) if found else None


###############################################################################
# GuestTarget --- an instance as an ssh target
###############################################################################

class GuestTarget(rawBuildSsh.SshTarget):
    """Named <guestName>-<N> (messages, and results under /bisos/var/rawBuild/<guestName>-<N>/), reached at
    its domain's address. Host keys are not recorded: a later instance may get the same address."""

    def __init__(self, spec: GuestSpec, instance: int,
                 debInstAcct=None, debInstAcctPasswd=None, debInstRootPasswd=None):
        super().__init__(instanceName(spec, instance), debInstAcct or spec.pars["debInstAcct"],
                         debInstAcctPasswd, debInstRootPasswd)
        self.spec = spec
        self.instance = instance
        self.dir = instancesDir(spec) / str(instance)
        self.host: str | None = None

    def hostObtain(self, waitSeconds: int = 0) -> str | None:
        deadline = time.time() + waitSeconds
        while True:
            uuid = instanceDomain(self.spec, self.instance)
            if uuid and (address := domainAddress(uuid)):
                self.host = address
                return address
            if time.time() >= deadline:
                return None
            time.sleep(5)

    def _sshArgv(self, remoteCmd):
        host = self.host or self.hostObtain() or "no-address"
        return ['sshpass', '-p', self.acctPasswd, 'ssh', '-o', 'StrictHostKeyChecking=no',
                '-o', 'UserKnownHostsFile=/dev/null', '-o', 'LogLevel=ERROR',
                '-o', 'ConnectTimeout=10', f"{self.acct}@{host}", remoteCmd]

    def deployArgs(self):
        """unsitedBisosDeploy.sh reaches the address, not the instance name."""
        saved, self.targetName = self.targetName, (self.host or self.hostObtain() or "no-address")
        try:
            return super().deployArgs()
        finally:
            self.targetName = saved


###############################################################################
# The steps around the ssh steps --- step(cmnd, target, ctx), as rawBuildSsh.
###############################################################################

def _vagrant(target: GuestTarget, *args: str) -> int:
    print(f"( cd {target.dir} && vagrant {' '.join(args)} )", flush=True)
    try:
        return subprocess.run(["vagrant", *args], cwd=target.dir, check=False).returncode
    except OSError as e:
        print(f"vagrant: {e}")
        return -1


def _addressReady(target: GuestTarget, step: str, waitSeconds: int = 300):
    """None when the domain has an address (its old host key dropped from ~/.ssh/known_hosts, for
    unsitedBisosDeploy.sh's own ssh), else a failed Outcome."""
    address = target.hostObtain(waitSeconds=waitSeconds)
    if address is None:
        return rawBuildSsh._fail(f"{step}: {target.targetName} has no address after {waitSeconds}s")
    subprocess.run(["ssh-keygen", "-R", address], capture_output=True, check=False)
    return None


def stepCreate(cmnd, target: GuestTarget, ctx):
    """A new instance: its Vagrantfile, vagrant up (the box, NAT), the domain's title; then its address."""
    spec = target.spec
    if target.dir.exists():
        return rawBuildSsh._fail(f"create: {target.dir} exists already")
    target.dir.mkdir(parents=True)
    (target.dir / "Vagrantfile").write_text(vagrantfileStr(spec, target.instance))
    rc = _vagrant(target, "up", "--provider=libvirt")
    uuid = instanceDomain(spec, target.instance)
    if uuid is None or domainState(uuid) is None:
        return rawBuildSsh._fail(f"create: {target.targetName}: no libvirt domain (vagrant up exited {rc})")
    dateTag = datetime.datetime.now().strftime("%Y-%m-%d %H:%M")
    _virsh("desc", uuid, "--config", "--title", f"{target.targetName} - rawBuildGuest.cs at {dateTag} - {spec.leaf.name}")
    if (failed := _addressReady(target, "create")) is not None:
        return failed
    return rawBuildSsh._ok(f"create: {target.targetName}: domain {domainName(uuid)}, at {target.host}"
                           f" (vagrant up exited {rc})")


def stepUp(cmnd, target: GuestTarget, ctx):
    """Start an existing (halted) instance; then its address."""
    rc = _vagrant(target, "up", "--provider=libvirt")
    uuid = instanceDomain(target.spec, target.instance)
    if uuid is None or domainState(uuid) != "running":
        return rawBuildSsh._fail(f"up: {target.targetName} is not running (vagrant up exited {rc})")
    if (failed := _addressReady(target, "up")) is not None:
        return failed
    return rawBuildSsh._ok(f"up: {target.targetName}: running, at {target.host}")


def stepHalt(cmnd, target: GuestTarget, ctx):
    """Shut the instance down. It stays defined: virt-manager lists it, shut off."""
    rc = _vagrant(target, "halt")
    uuid = instanceDomain(target.spec, target.instance)
    state = domainState(uuid) if uuid else None
    if state != "shut off":
        return rawBuildSsh._fail(f"halt: {target.targetName} is {state or 'not defined'} (vagrant halt exited {rc})")
    return rawBuildSsh._ok(f"halt: {target.targetName}: shut off, still defined")


def stepDestroy(cmnd, target: GuestTarget, ctx):
    """Remove the instance's domain and its disk. Its directory stays, with its record (procGuest.log)."""
    uuid = instanceDomain(target.spec, target.instance)
    rc = _vagrant(target, "destroy", "--force")
    if uuid and domainState(uuid) is not None:
        return rawBuildSsh._fail(f"destroy: {target.targetName}: the domain is still defined (vagrant destroy exited {rc})")
    return rawBuildSsh._ok(f"destroy: {target.targetName}: no domain")


# The steps of a guest, in pipeline order: the VM lifecycle around the ssh steps.
guestStepTable = {
    'create':  stepCreate,
    'up':      stepUp,
    **rawBuildSsh.sshStepTable,
    'halt':    stepHalt,
    'destroy': stepDestroy,
}


###############################################################################
# The record of each procGuest run, in the instance directory; guestVerify reads it.
###############################################################################

recordName = "procGuest.log"


def runRecord(target: GuestTarget, stepsList: list[str], passed: bool) -> None:
    if not target.dir.is_dir():
        return
    dateTag = datetime.datetime.now().strftime("%Y-%m-%dT%H:%M:%S")
    with open(target.dir / recordName, "a") as record:
        record.write(f"{dateTag} steps={stepsList} {'ok' if passed else 'fail'}\n")


def lastRecord(spec: GuestSpec, instance: int, step: str) -> str | None:
    """The last record line of a run that had step; None when there is none."""
    record = instancesDir(spec) / str(instance) / recordName
    if not record.is_file():
        return None
    lines = [line for line in record.read_text().splitlines() if f"'{step}'" in line]
    return lines[-1] if lines else None


def vagrantHasBox(box: str) -> bool | None:
    """True when the user's Vagrant has the box; None when vagrant cannot list its boxes."""
    try:
        p = subprocess.run(["vagrant", "box", "list"], capture_output=True, text=True, timeout=120, check=False)
    except (OSError, subprocess.TimeoutExpired):
        return None
    if p.returncode != 0:
        return None
    return any(line.split(" (")[0].strip() == box for line in p.stdout.splitlines())


def verifyProblems(spec: GuestSpec) -> list[str]:
    """Read only: the box is in Vagrant; the last instance's domain is defined; its last run with reach passed."""
    problems = spec.problems()
    if problems:
        return problems
    has = vagrantHasBox(spec.vagBaseBox)
    print(f"{'box':12} {spec.vagBaseBox}: {'in Vagrant' if has else 'NOT in Vagrant' if has is False else 'vagrant failed'}")
    if has is None:
        problems.append("vagrant box list failed")
    elif not has:
        problems.append(f"box {spec.vagBaseBox} not in Vagrant")
    known = instances(spec)
    if not known:
        print(f"{'instance':12} none under {instancesDir(spec)}")
        return problems + [f"no instance of {spec.guestName}"]
    last = known[-1]
    uuid = instanceDomain(spec, last)
    state = domainState(uuid) if uuid else None
    print(f"{'instance':12} {instanceName(spec, last)}: {state or 'no domain'}"
          + (f" ({domainName(uuid)})" if state else ""))
    if state is None:
        problems.append(f"{instanceName(spec, last)} has no domain")
    record = lastRecord(spec, last, "reach")
    print(f"{'last reach':12} {record or 'none'}")
    if record is None or not record.endswith(" ok"):
        problems.append(f"{instanceName(spec, last)}: no passed run with reach")
    return problems
