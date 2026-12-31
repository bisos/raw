#!/usr/bin/env python
# -*- coding: utf-8 -*-

""" #+begin_org
* ~[Summary]~ :: A =CmndSvc= for rebuilding Raw-BISOS guests (KVM VMs, VAG). See ./README.org.
#+end_org """

####+BEGIN: b:py3:cs:file/dblockControls :classification "cs-mu"
""" #+begin_org
* [[elisp:(org-cycle)][| /Control Parameters Of This File/ |]] :: dblk ctrls classifications=cs-mu
#+BEGIN_SRC emacs-lisp
(setq-local b:dblockControls t) ; (setq-local b:dblockControls nil)
(put 'b:dblockControls 'py3:cs:Classification "cs-mu") ; one of cs-mu, cs-u, cs-lib, bpf-lib, pyLibPure
#+END_SRC
#+RESULTS:
: cs-mu
#+end_org """
####+END:

####+BEGIN: b:prog:file/proclamations :outLevel 1
""" #+begin_org
* *[[elisp:(org-cycle)][| Proclamations |]]* :: Libre-Halaal Software --- Part Of BISOS ---  Poly-COMEEGA Format.
** This is Libre-Halaal Software. © Neda Communications, Inc. Subject to AGPL.
** It is part of BISOS (ByStar Internet Services OS)
** Best read and edited  with Blee in Poly-COMEEGA (Polymode Colaborative Org-Mode Enhance Emacs Generalized Authorship)
#+end_org """
####+END:

####+BEGIN: b:prog:file/particulars :authors ("./inserts/authors-mb.org")
""" #+begin_org
* *[[elisp:(org-cycle)][| Particulars |]]* :: Authors, version
** This File: /bisos/git/auth/bxRepos/bisos/raw/rebuild/rawBuildGuest.cs
** Authors: Mohsen BANAN, http://mohsen.banan.1.byname.net/contact
#+end_org """
####+END:

####+BEGIN: b:py3:file/particulars-csInfo :status "inUse"
""" #+begin_org
* *[[elisp:(org-cycle)][| Particulars-csInfo |]]*
#+end_org """
import typing
csInfo: typing.Dict[str, typing.Any] = { 'moduleName': ['rawBuildGuest'], }
csInfo['version'] = '202409222627'
csInfo['status']  = 'inUse'
csInfo['panel'] = 'rawBuildGuest-Panel.org'
csInfo['groupingType'] = 'IcmGroupingType-pkged'
csInfo['cmndParts'] = 'IcmCmndParts[common] IcmCmndParts[param]'
####+END:

""" #+begin_org
* [[elisp:(org-cycle)][| ~Description~ |]] :: [[file:/bisos/git/auth/bxRepos/blee-binders/bisos-core/PyFwrk/bisos-pip/bisos.cs/_nodeBase_/fullUsagePanel-en.org][BISOS CmndSvcs Panel]]   [[elisp:(org-cycle)][| ]]

Top-level orchestrator for rebuilding Raw-BISOS guests (KVM VMs) from Fresh-Debian.
A guest leaf is a public bro_ (=--guest=, or =--freshDeb= mapped to one): its file params name the box, the
sizing and the install account. Each =create= makes a new numbered instance (a Vagrantfile, vagrant-libvirt);
once up, a guest is a box, so the ssh steps of =rawBuildSsh.py= run on it (=rawBuildVag.py=).
Sited guests, from a BPO, stay with =sysCharGuestMaterialize.sh=.

See ./README.org for the bigger picture (Boxes, Guests and Containers).

** Status: Written 2026-12-31 (AI-WorkPlan.org 3.6); vagrant up not yet run on a box.
#+end_org """

####+BEGIN: b:prog:file/orgTopControls :outLevel 1
""" #+begin_org
* [[elisp:(org-cycle)][| Controls |]] :: [[elisp:(delete-other-windows)][(1)]] | [[elisp:(show-all)][Show-All]]  [[elisp:(org-shifttab)][Overview]]  [[elisp:(progn (org-shifttab) (org-content))][Content]] | [[file:Panel.org][Panel]] | [[elisp:(blee:ppmm:org-mode-toggle)][Nat]] | [[elisp:(bx:org:run-me)][Run]] | [[elisp:(bx:org:run-me-eml)][RunEml]] | [[elisp:(progn (save-buffer) (kill-buffer))][S&Q]]  [[elisp:(save-buffer)][Save]]  [[elisp:(kill-buffer)][Quit]] [[elisp:(org-cycle)][| ]]
** /Version Control/ ::  [[elisp:(call-interactively (quote cvs-update))][cvs-update]]  [[elisp:(vc-update)][vc-update]] | [[elisp:(bx:org:agenda:this-file-otherWin)][Agenda-List]]  [[elisp:(bx:org:todo:this-file-otherWin)][ToDo-List]]

#+end_org """
####+END:

####+BEGIN: b:py3:file/workbench :outLevel 1
""" #+begin_org
* [[elisp:(org-cycle)][| Workbench |]] :: [[elisp:(python-check (format "/bisos/venv/py3/bisos3/bin/python -m pyclbr %s" (bx:buf-fname))))][pyclbr]] || [[elisp:(python-check (format "/bisos/venv/py3/bisos3/bin/python -m pydoc ./%s" (bx:buf-fname))))][pydoc]] || [[elisp:(python-check (format "/bisos/pipx/bin/pyflakes %s" (bx:buf-fname)))][pyflakes]] | [[elisp:(python-check (format "/bisos/pipx/bin/pychecker %s" (bx:buf-fname))))][pychecker (executes)]] | [[elisp:(python-check (format "/bisos/pipx/bin/pycodestyle %s" (bx:buf-fname))))][pycodestyle]] | [[elisp:(python-check (format "/bisos/pipx/bin/flake8 %s" (bx:buf-fname))))][flake8]] | [[elisp:(python-check (format "/bisos/pipx/bin/pylint %s" (bx:buf-fname))))][pylint]]  [[elisp:(org-cycle)][| ]]
#+end_org """
####+END:

####+BEGIN: b:py3:cs:framework/imports :basedOn "classification"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] *Imports* =Based on Classification=cs-mu=
#+end_org """
from bisos import b
from bisos.b import cs
from bisos.b import b_io
from bisos.common import csParam

import collections
####+END:

import rawBuildSsh
import rawBuildVag

""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] ~csuList emacs-list Specifications~  [[elisp:(blee:org:code-block/above-run)][ /Eval Below/ ]] [[elisp:(org-cycle)][| ]]
#+BEGIN_SRC emacs-lisp
(setq  b:py:cs:csuList
  (list
   "bisos.csPlayer.bleep"
   "rawBuild_csu"
 ))
#+END_SRC
#+RESULTS:
| bisos.csPlayer.bleep | rawBuild_csu |
#+end_org """

####+BEGIN: b:py3:cs:framework/csuListProc :pyImports t :csuImports t :csuParams t :csmuParams nil
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] ~Process CSU List~ with /2/ in csuList pyImports=t csuImports=t csuParams=t
#+end_org """

from bisos.csPlayer import bleep
import rawBuild_csu

csuList = [ 'bisos.csPlayer.bleep', 'rawBuild_csu', ]

g_importedCmndsModules = cs.csuList_importedModules(csuList)

def g_extraParams():
    csParams = cs.param.CmndParamDict()
    cs.csuList_commonParamsSpecify(csuList, csParams)
    cs.argsparseBasedOnCsParams(csParams)

####+END:

####+BEGIN: b:py3:cs:main/exposedSymbols :classes ()
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] ~CS Controls and Exposed Symbols List Specification~ with /0/ in Classes List
#+end_org """
####+END:

cs.invOutcomeReportControl(cmnd=True, ro=True)

####+BEGIN: blee:bxPanel:foldingSection :outLevel 0 :sep nil :title "CmndSvcs" :anchor ""  :extraInfo "Command Services Section"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*     [[elisp:(outline-show-subtree+toggle)][| _CmndSvcs_: |]]  Command Services Section  [[elisp:(org-shifttab)][<)]] E|
#+end_org """
####+END:

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "examples" :extent "verify" :ro "noCli" :comment "FrameWrk: CS-Main-Examples" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<examples>>  *FrameWrk: CS-Main-Examples*  =verify= ro=noCli   [[elisp:(org-cycle)][| ]]
#+end_org """
class examples(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}
    rtInvConstraints = cs.rtInvoker.RtInvoker.new_noRo() # NO RO From CLI

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:
        """FrameWrk: CS-Main-Examples"""
        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        self.cmndDocStr(f""" #+begin_org
***** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Conventional top level example.
        #+end_org """)

        cs.examples.myName(cs.G.icmMyName(), cs.G.icmMyFullName())
        cs.examples.commonBrief()

        od = collections.OrderedDict
        cmnd = cs.examples.cmndEnter
        literal = cs.examples.execInsert

        # A guest leaf (a public bro_) and its numbered instances. AI-WorkPlan.org 3.6.
        deb13 = od(freshDeb='13')
        leaf = rawBuildVag.freshDebGuests['13']
        cs.examples.menuChapter(f'=Guest Instances --- freshDeb 13: {leaf.name}=')
        cmnd('guestsPs', pars=deb13, comment=" # the instances, their domains, states and addresses")
        cmnd('guestVerify', pars=deb13, comment=" # read only: the box, the last instance defined, its last reach passed")
        cmnd('guestVagrantfile', pars=deb13, comment=" # the Vagrantfile that the next create writes")

        cs.examples.menuChapter('=Build a Guest --- each create is a new numbered instance (all kept)=')
        cmnd('procGuest', pars=od(**deb13, steps=['create', 'reach', 'halt']),
             comment=" # boot only, left defined and shut off (the kvmImages CBM)")
        cmnd('procGuest', pars=od(**deb13, steps=['create', 'reach']),
             comment=" # boot only, left running")
        cmnd('procGuest', pars=od(**deb13, steps=['create', 'reach', 'rawBisosBase', 'reboot', 'rawBisosCBMs', 'verify', 'halt']),
             comment=" # CI: Raw-BISOS on a fresh guest")
        cmnd('procGuest', pars=od(guest=str(leaf), steps=['create', 'reach', 'halt']),
             comment=" # the leaf by its path")

        cs.examples.menuChapter('=On the Last Instance (or --instance=N)=')
        cmnd('procGuest', pars=od(**deb13, steps=['up', 'reach']), comment=" # start it again")
        cmnd('procGuest', pars=od(**deb13, steps=['reach', 'rawBisosCBMs', 'verify']), comment=" # CBMs + verify")
        cmnd('procGuest', pars=od(**deb13, steps=['halt']), comment=" # shut it off; it stays defined")
        cmnd('procGuest', pars=od(**deb13, instance='1', steps=['destroy']),
             comment=" # remove instance 1's domain and disk (its directory and record stay)")

        cs.examples.menuChapter('=Lower Layers --- vagrant, virsh=')
        literal(f"ls {rawBuildVag.guestsBase}/*")
        literal("vagrant box list")
        literal(f"virsh -c {rawBuildVag.libvirtUri} list --all")
        literal("virt-manager")
        literal("sysCharGuestMaterialize.sh   # sited guests, from a BPO")

        return(cmndOutcome)


####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "procGuest" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "guest freshDeb instance steps debInstAcct debInstAcctPasswd debInstRootPasswd" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<procGuest>>  =verify= parsOpt=guest freshDeb instance steps debInstAcct debInstAcctPasswd debInstRootPasswd ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class procGuest(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ 'guest', 'freshDeb', 'instance', 'steps', 'debInstAcct', 'debInstAcctPasswd', 'debInstRootPasswd', ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
             guest: typing.Optional[str]=None,  # Cs Optional Param
             freshDeb: typing.Optional[str]=None,  # Cs Optional Param
             instance: typing.Optional[str]=None,  # Cs Optional Param
             steps: typing.Optional[str]=None,  # Cs Optional Param
             debInstAcct: typing.Optional[str]=None,  # Cs Optional Param
             debInstAcctPasswd: typing.Optional[str]=None,  # Cs Optional Param
             debInstRootPasswd: typing.Optional[str]=None,  # Cs Optional Param
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {'guest': guest, 'freshDeb': freshDeb, 'instance': instance, 'steps': steps, 'debInstAcct': debInstAcct, 'debInstAcctPasswd': debInstAcctPasswd, 'debInstRootPasswd': debInstRootPasswd, }
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
        guest = csParam.mappedValue('guest', guest)
        freshDeb = csParam.mappedValue('freshDeb', freshDeb)
        instance = csParam.mappedValue('instance', instance)
        steps = csParam.mappedValue('steps', steps)
        debInstAcct = csParam.mappedValue('debInstAcct', debInstAcct)
        debInstAcctPasswd = csParam.mappedValue('debInstAcctPasswd', debInstAcctPasswd)
        debInstRootPasswd = csParam.mappedValue('debInstRootPasswd', debInstRootPasswd)
####+END:
        self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Run the steps on a guest instance, serially, fail-fast.

        The guest leaf is =--guest= (a path), else =--freshDeb= (13: bro_rawBisos/bro_sysChar_guest_freshDebian13).
        =create= (first, if at all) makes the next numbered instance; the other steps act on =--instance=, by
        default the last. Steps: =create=, =up= (start a halted instance), the ssh steps of rawBuildSsh.py
        (=reach=, =deBisosIfy=, =rawBisosBase=, =reboot=, =rawBisosCBMs=, =verify=), =halt= (shut off, still
        defined) and =destroy=. The install account is the leaf's (vagrant). Each run is recorded in the
        instance's procGuest.log.
        #+end_org """)

        self.captureRunStr(""" #+begin_org
#+begin_src sh :results output :session shared
  rawBuildGuest.cs -i procGuest --freshDeb=13 --steps='["create", "reach", "halt"]'
#+end_src
#+RESULTS:
        #+end_org """)

        if (spec := _guestSpec(guest, freshDeb)) is None:
            return failed(cmndOutcome)
        if (stepsList := rawBuildSsh.stepsListParse(steps, rawBuildVag.guestStepTable)) is None:
            return failed(cmndOutcome)
        if (n := _instanceOf(spec, instance, stepsList)) is None:
            return failed(cmndOutcome)
        target = rawBuildVag.GuestTarget(spec, n, debInstAcct, debInstAcctPasswd, debInstRootPasswd)
        passed = rawBuildSsh.stepsRun(self, target, stepsList, rawBuildVag.guestStepTable)
        rawBuildVag.runRecord(target, stepsList, passed)
        if not passed:
            return failed(cmndOutcome)
        return cmndOutcome

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "guestsPs" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "guest freshDeb" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<guestsPs>>  =verify= parsOpt=guest freshDeb ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class guestsPs(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ 'guest', 'freshDeb', ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
             guest: typing.Optional[str]=None,  # Cs Optional Param
             freshDeb: typing.Optional[str]=None,  # Cs Optional Param
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {'guest': guest, 'freshDeb': freshDeb, }
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
        guest = csParam.mappedValue('guest', guest)
        freshDeb = csParam.mappedValue('freshDeb', freshDeb)
####+END:
        self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  The guest's instances: domain, state, and address when running.
        #+end_org """)

        if (spec := _guestSpec(guest, freshDeb)) is None:
            return failed(cmndOutcome)
        known = rawBuildVag.instances(spec)
        if not known:
            print(f"{spec.guestName}: no instance under {rawBuildVag.instancesDir(spec)}")
        for n in known:
            uuid = rawBuildVag.instanceDomain(spec, n)
            state = rawBuildVag.domainState(uuid) if uuid else None
            address = rawBuildVag.domainAddress(uuid) if state == "running" else None
            print(f"{rawBuildVag.instanceName(spec, n):24} {(rawBuildVag.domainName(uuid) if state else None) or '-':28}"
                  f" {state or 'no domain':10} {address or ''}")
        return cmndOutcome.set(opError=b.op.OpError.Success, opResults=known)

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "guestVerify" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "guest freshDeb" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<guestVerify>>  =verify= parsOpt=guest freshDeb ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class guestVerify(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ 'guest', 'freshDeb', ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
             guest: typing.Optional[str]=None,  # Cs Optional Param
             freshDeb: typing.Optional[str]=None,  # Cs Optional Param
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {'guest': guest, 'freshDeb': freshDeb, }
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
        guest = csParam.mappedValue('guest', guest)
        freshDeb = csParam.mappedValue('freshDeb', freshDeb)
####+END:
        self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Read only: the box is in Vagrant, the last instance's domain is defined,
        and its last run with =reach= passed. Last line: =guest verify: ok|fail= (the kvmImages CBM's verify).
        #+end_org """)

        if (spec := _guestSpec(guest, freshDeb)) is None:
            print("guest verify: fail, the guest leaf")
            return failed(cmndOutcome)
        problems = rawBuildVag.verifyProblems(spec)
        if problems:
            print(f"guest verify: fail, {len(problems)} problem(s): {', '.join(problems)}")
            return failed(cmndOutcome)
        print("guest verify: ok")
        return cmndOutcome

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "guestVagrantfile" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "guest freshDeb instance" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<guestVagrantfile>>  =verify= parsOpt=guest freshDeb instance ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class guestVagrantfile(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ 'guest', 'freshDeb', 'instance', ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
             guest: typing.Optional[str]=None,  # Cs Optional Param
             freshDeb: typing.Optional[str]=None,  # Cs Optional Param
             instance: typing.Optional[str]=None,  # Cs Optional Param
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {'guest': guest, 'freshDeb': freshDeb, 'instance': instance, }
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
        guest = csParam.mappedValue('guest', guest)
        freshDeb = csParam.mappedValue('freshDeb', freshDeb)
        instance = csParam.mappedValue('instance', instance)
####+END:
        self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  The Vagrantfile of =--instance=, by default of the next one (what a create writes).
        #+end_org """)

        if (spec := _guestSpec(guest, freshDeb)) is None:
            return failed(cmndOutcome)
        known = rawBuildVag.instances(spec)
        n = int(instance) if instance else ((known[-1] + 1) if known else 1)
        print(rawBuildVag.vagrantfileStr(spec, n), end="")
        return cmndOutcome


####+BEGIN: bx:cs:py3:section :title "Support Functions"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  /Section/    [[elisp:(outline-show-subtree+toggle)][||]] *Support Functions*  [[elisp:(org-cycle)][| ]]
#+end_org """
####+END:

def _guestSpec(guest: str | None, freshDeb: str | None) -> rawBuildVag.GuestSpec | None:
    """The guest leaf's parameters; None after a usage error."""
    if (leaf := rawBuildVag.guestLeaf(guest, freshDeb)) is None:
        return None
    spec = rawBuildVag.GuestSpec(leaf)
    if problems := spec.problems():
        b_io.eh.problem_usageError(f"guest leaf: {problems}")
        return None
    return spec


def _instanceOf(spec: rawBuildVag.GuestSpec, instance: str | None, stepsList: list[str]) -> int | None:
    """create: the next instance (create must be first, no --instance). Else --instance, by default the last."""
    known = rawBuildVag.instances(spec)
    if 'create' in stepsList:
        if stepsList[0] != 'create':
            b_io.eh.problem_usageError("create must be the first step")
            return None
        if instance:
            b_io.eh.problem_usageError("create makes the next instance: --instance is for an existing one")
            return None
        return (known[-1] + 1) if known else 1
    if not known:
        b_io.eh.problem_usageError(f"{spec.guestName} has no instance: start with the create step")
        return None
    if instance is None:
        return known[-1]
    if not str(instance).isdigit() or int(instance) not in known:
        b_io.eh.problem_usageError(f"no instance {instance} of {spec.guestName}; known: {known}")
        return None
    return int(instance)

####+BEGIN: blee:bxPanel:foldingSection :outLevel 0 :sep nil :title "Main" :anchor ""  :extraInfo "Framework DBlock"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*     [[elisp:(outline-show-subtree+toggle)][| _Main_: |]]  Framework DBlock  [[elisp:(org-shifttab)][<)]] E|
#+end_org """
####+END:

####+BEGIN: b:py3:cs:framework/main :csInfo "csInfo" :noCmndEntry "examples" :extraParamsHook "g_extraParams" :importedCmndsModules "g_importedCmndsModules"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] =g_csMain= (csInfo, _examples_, g_extraParams, g_importedCmndsModules)
#+end_org """

if __name__ == '__main__':
    cs.main.g_csMain(
        csInfo=csInfo,
        noCmndEntry=examples,  # specify a Cmnd name
        extraParamsHook=g_extraParams,
        importedCmndsModules=g_importedCmndsModules,
    )

####+END:

####+BEGIN: b:py3:cs:framework/endOfFile :basedOn "classification"
""" #+begin_org
* [[elisp:(org-cycle)][| *End-Of-Editable-Text* |]] :: emacs and org variables and control parameters
#+end_org """

#+STARTUP: showall

### local variables:
### no-byte-compile: t
### end:
####+END:
