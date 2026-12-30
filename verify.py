from pathlib import Path
from PIL import Image
from pypdf import PdfReader
import subprocess,os,time,tempfile,struct,shutil
os.environ['PRINTPDF_TEST']='1'
def check(f,im,dpi,profile):
    out=f.with_suffix('.pdf')
    if not out.exists():
        t=time.perf_counter()
        subprocess.run([str(Path('PrintPDF.exe').resolve()),str(f)],check=True,timeout=30)
        print(round(time.perf_counter()-t,3))
    page=PdfReader(out,strict=True).pages[0]
    obj=page['/Resources']['/XObject']['/Im']
    assert obj.get_data()==im.tobytes(),im.mode
    if profile: assert obj['/ColorSpace'][1].get_object().get_data()==profile
    for l,p,d in zip((page.mediabox.width,page.mediabox.height),im.size,dpi):
        assert abs(float(l)-p*72/d)<0.0001,(l,p,d)
    print(im.mode,im.size,'OK')
with tempfile.TemporaryDirectory(dir='.') as tmp:
    for f in Path('ملفات psd').glob('*.psd'):
        im=Image.open(f)
        icc=im.info['icc_profile']
        copy=Path(tmp)/f.name
        shutil.copyfile(f,copy)
        check(copy,im,(300,300),icc)
        small=im.resize((128,95))
        tif=Path(tmp)/(im.mode+'.tif')
        small.save(tif,dpi=(200,300),icc_profile=icc,compression='tiff_lzw')
        check(tif,small,(200,300),icc)
    f=Path(tmp)/'test.psb'
    res=b'8BIM'+struct.pack('>H2xII4xI4x',1005,16,300<<16,300<<16)
    f.write_bytes(struct.pack('>4sH6xHIIHHII',b'8BPS',2,3,1,2,8,3,0,len(res))+res+bytes(10)+bytes(range(6)))
    check(f,Image.frombytes('RGB',(2,1),bytes([0,2,4,1,3,5])),(300,300),None)

