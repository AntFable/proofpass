#!/usr/bin/env python3
"""Fetch two pinned public packages; verify integrity and exact files, never run package code."""
import argparse, base64, hashlib, io, json, pathlib, shutil, tarfile, tempfile, urllib.request
ROOT=pathlib.Path(__file__).resolve().parents[1]
MAX_ARCHIVE=40*1024*1024
LOCK=json.loads((ROOT/'scripts/vendor-lock.json').read_text())['packages']
def hash256(b): return hashlib.sha256(b).hexdigest()
def check_archive(b,spec):
    if len(b)>MAX_ARCHIVE: raise ValueError('Package exceeds size limit')
    actual='sha512-'+base64.b64encode(hashlib.sha512(b).digest()).decode('ascii')
    if actual!=spec['integrity']: raise ValueError('Package integrity mismatch')
def safe_rel(name):
    p=pathlib.PurePosixPath(name)
    if p.is_absolute() or '\\' in name or not p.parts or any(x in ('.','..','') for x in p.parts): raise ValueError('Unsafe vendor path')
    return pathlib.Path(*p.parts)
def verify_tree(vendor):
    expected={safe_rel(f['path']):f['sha256'] for spec in LOCK.values() for f in spec['files']}
    actual={p.relative_to(vendor) for p in vendor.rglob('*') if p.is_file()}
    if actual!=set(expected): raise ValueError('Vendor file list differs from lock; hydrate a fresh checkout')
    for rel,h in expected.items():
        p=vendor/rel
        if p.is_symlink() or hash256(p.read_bytes())!=h: raise ValueError(f'Vendor file mismatch: {rel}')
    return len(expected)
def get_archive(name,spec,cache):
    if cache:
        p=cache/(name+'.tgz')
        if p.is_file():
            if p.stat().st_size>MAX_ARCHIVE: raise ValueError('Cached package too large')
            b=p.read_bytes();check_archive(b,spec);return b
    req=urllib.request.Request(spec['url'],headers={'User-Agent':'ProofPass-source-preparation/1.0'})
    with urllib.request.urlopen(req,timeout=60) as f: b=f.read(MAX_ARCHIVE+1)
    check_archive(b,spec);return b
def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--cache-dir',type=pathlib.Path,help='Use explicitly supplied verified .tgz downloads instead of network when present');ap.add_argument('--verify-only',action='store_true');a=ap.parse_args();vendor=ROOT/'dist/vendor'
    if vendor.is_symlink(): raise ValueError('Refusing symlink vendor directory')
    if a.verify_only or vendor.exists():
        print(f'Verified {verify_tree(vendor)} exact vendor files.');return
    with tempfile.TemporaryDirectory(prefix='proofpass-vendor-',dir=ROOT/'dist') as t:
        staged=pathlib.Path(t)/'vendor';staged.mkdir()
        for name,spec in LOCK.items():
            b=get_archive(name,spec,a.cache_dir)
            with tarfile.open(fileobj=io.BytesIO(b),mode='r:gz') as tar:
                for f in spec['files']:
                    m=tar.getmember(f['member']);
                    if not m.isfile() or m.size>MAX_ARCHIVE: raise ValueError('Unexpected package member type/size')
                    payload=tar.extractfile(m).read()
                    if hash256(payload)!=f['sha256']:raise ValueError('Locked file bytes differ: '+f['path'])
                    out=staged/safe_rel(f['path']);out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(payload)
        n=verify_tree(staged);staged.rename(vendor);print(f'Hydrated {n} exact vendor files; runtime remains offline.')
if __name__=='__main__': main()
