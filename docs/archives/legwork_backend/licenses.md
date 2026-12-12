# legwork_backend third-party materials

## Project findings

Fitting and OCR involve third-party models, provider services and user images. The installed Python license does not establish rights in model weights, garment imagery, or provider responses.

[License conditions and audit method](../../archive-licenses.md)

## Evidence coverage

412 distinct blobs across 13 distinct project trees. Each manifest or notice links to one occurrence of its exact bytes. Ref tips sharing a tree are grouped below.

## Preserved snapshots

- 02a8ad5361645f24a0e3202ca7b8d2f2e837de22 - refs/heads/legwork_backend/chore/release-prep (b0ca80fd54560be27923a2013b0514a08d6a7d03)
- 15aca6c8e12f05ec902742146890a4c9c74c5d58 - main (2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2), refs/heads/legwork_backend/main (be98bbffe0cf64236948e916d252486835796bfe)
- 2327e75ff4ef361140ebaafc06029b5c1b9529c8 - refs/heads/legwork_backend/feature/tryon-openai (0fdb4a385c18550c33a23cef7e0c1c515ee99551)
- 2ab148b0cfe7a8f64e3b2b640d9737258b0f6d91 - refs/heads/legwork_backend/chore/final-integration (76a5bf91086a103a6cac8c391b0c390ee02dcb91)
- 3d3ec1008905d7161507ca7c01b03accc3d3af7d - refs/heads/legwork_backend/feature/be-b-file-job (7e3d652ac4fdf2208aa3cfa00ad029ed9949cbf3)
- 6923271c64b61e20b891e783f7fcc3e2635c7f33 - refs/heads/legwork_backend/feature/be-b-recommendation-coordi (1970028e36e945c234030148d2606708e807baba)
- 6bd8f4a2119a369533ec549a7fcdb88d04898b2f - refs/heads/legwork_backend/feature/avatar-mannequin (cc66a9779e870f4d5d4548cf70be6481434d9123)
- 74f2a2fe00ff02bc01153f127cc6186984c1833b - refs/heads/legwork_backend/chore/deploy-infra (4d2337853cfdfb63681350cd02fc886072966d31)
- 7f0b3605f8ac450b0279fb06e5f572b218bfa00b - refs/heads/legwork_backend/feature/be-b-tryon (59486f13a601d87479900179b7bec08cc08c3fae)
- 8e5fbc51b42e3632a57fb27c9e682dfb5bdc637e - refs/heads/legwork_backend/feature/be-b-diagnosis-repair (238e9e090a9f3566536175692bd2f7c001d08c92)
- c329503e47822fa338fb8d8e6bc91c65b7de3904 - refs/heads/legwork_backend/feature/be-b-ocr (adf868f3a2e1811c7f5a5dabbed609e085f7dc75)
- d9c493ac6cfc29b931920b3ee44422ae8fc2fb51 - refs/heads/legwork_backend/feature/backend-a (3a9ab69d5f111a911710d0d090deea771ef26d0b)
- ddfcbced436745ea927b5d3f11ee5594797d0eb4 - refs/heads/legwork_backend/chore/mcm-catalog-seed (864323d61d5ffe4836edd48e203d0d46de49936b)

## Dependency evidence

- [pyproject.toml](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/pyproject.toml) - 3f79443bff39847a67faf8848e435292fded41a9
- [pyproject.toml](https://github.com/Sipsam/Archive/blob/4d2337853cfdfb63681350cd02fc886072966d31/legwork_backend/pyproject.toml) - 44bfb8e7424f5a6c532d28bb4e05b77a9ddaf9f0
- [pyproject.toml](https://github.com/Sipsam/Archive/blob/7e3d652ac4fdf2208aa3cfa00ad029ed9949cbf3/legwork_backend/pyproject.toml) - bfef97ce2f48f35c915d227a0d9c3938c6a0cb53
- [requirements.txt](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/requirements.txt) - 28d117242900167acc94904f0d5c300ad46c28bc
- [requirements.txt](https://github.com/Sipsam/Archive/blob/4d2337853cfdfb63681350cd02fc886072966d31/legwork_backend/requirements.txt) - 430d270f754a214f4228eaf3cd7dd67d6be0e9c9
- [requirements.txt](https://github.com/Sipsam/Archive/blob/76a5bf91086a103a6cac8c391b0c390ee02dcb91/legwork_backend/requirements.txt) - 2b86061fdaffc3a599e81e32b2bf9ba2ce2decfe

## Declared and resolved packages

License values identify archive declarations or linked version-specific registry metadata. Version ranges identify requested versions. Package distribution notices, modification history and inclusion in shipped artifacts require independent verification.

| Material | Version | Relationship | Declared license | Official package source |
| --- | --- | --- | --- | --- |
| Mako | ==1.4.1 | declared | MIT | [version metadata](https://pypi.org/pypi/Mako/1.4.1/json) |
| MarkupSafe | ==3.0.3 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/MarkupSafe/3.0.3/json) |
| PyJWT | ==2.13.0 | declared | MIT | [version metadata](https://pypi.org/pypi/PyJWT/2.13.0/json) |
| PyYAML | ==6.0.2 | declared | MIT License | [version metadata](https://pypi.org/pypi/PyYAML/6.0.2/json) |
| PyYAML | ==6.0.3 | declared | MIT License | [version metadata](https://pypi.org/pypi/PyYAML/6.0.3/json) |
| Pygments | ==2.20.0 | declared | BSD-2-Clause | [version metadata](https://pypi.org/pypi/Pygments/2.20.0/json) |
| SQLAlchemy | ==2.0.52 | declared | MIT | [version metadata](https://pypi.org/pypi/SQLAlchemy/2.0.52/json) |
| aiohappyeyeballs | ==2.7.1 | declared | Python Software Foundation License | [version metadata](https://pypi.org/pypi/aiohappyeyeballs/2.7.1/json) |
| aiohttp | ==3.14.3 | declared | Apache-2.0 AND MIT | [version metadata](https://pypi.org/pypi/aiohttp/3.14.3/json) |
| aiosignal | ==1.4.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/aiosignal/1.4.0/json) |
| aistudio_sdk | ==0.3.9 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/aistudio_sdk/0.3.9/json) |
| alembic | ==1.19.1 | declared | MIT | [version metadata](https://pypi.org/pypi/alembic/1.19.1/json) |
| annotated-types | ==0.8.0 | declared | MIT | [version metadata](https://pypi.org/pypi/annotated-types/0.8.0/json) |
| anyio | ==4.14.2 | declared | MIT | [version metadata](https://pypi.org/pypi/anyio/4.14.2/json) |
| asyncpg | ==0.30.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/asyncpg/0.30.0/json) |
| attrs | ==26.1.0 | declared | MIT | [version metadata](https://pypi.org/pypi/attrs/26.1.0/json) |
| bce-python-sdk | ==0.9.76 | declared | Apache License 2.0 | [version metadata](https://pypi.org/pypi/bce-python-sdk/0.9.76/json) |
| bcrypt | ==4.3.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/bcrypt/4.3.0/json) |
| certifi | ==2026.7.22 | declared | Mozilla Public License 2.0 (MPL 2.0) | [version metadata](https://pypi.org/pypi/certifi/2026.7.22/json) |
| chardet | ==7.5.1 | declared | 0BSD | [version metadata](https://pypi.org/pypi/chardet/7.5.1/json) |
| charset-normalizer | ==3.5.0 | declared | MIT | [version metadata](https://pypi.org/pypi/charset-normalizer/3.5.0/json) |
| click | ==8.4.2 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/click/8.4.2/json) |
| colorama | ==0.4.6 | declared | BSD License | [version metadata](https://pypi.org/pypi/colorama/0.4.6/json) |
| colorlog | ==6.12.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/colorlog/6.12.0/json) |
| crc32c | ==2.8 | declared | GNU Lesser General Public License v2 or later (LGPLv2+) | [version metadata](https://pypi.org/pypi/crc32c/2.8/json) |
| distro | ==1.9.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/distro/1.9.0/json) |
| fastapi | ==0.116.2 | declared | MIT License | [version metadata](https://pypi.org/pypi/fastapi/0.116.2/json) |
| filelock | ==3.32.3 | declared | MIT | [version metadata](https://pypi.org/pypi/filelock/3.32.3/json) |
| frozenlist | ==1.8.0 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/frozenlist/1.8.0/json) |
| fsspec | ==2026.7.0 | declared | unverified | [source](https://pypi.org/project/fsspec/2026.7.0/) |
| future | ==1.0.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/future/1.0.0/json) |
| greenlet | ==3.5.5 | declared | MIT AND PSF-2.0 | [version metadata](https://pypi.org/pypi/greenlet/3.5.5/json) |
| h11 | ==0.16.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/h11/0.16.0/json) |
| hf-xet | ==1.6.0 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/hf-xet/1.6.0/json) |
| httpcore | ==1.0.9 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/httpcore/1.0.9/json) |
| httptools | ==0.8.0 | declared | MIT | [version metadata](https://pypi.org/pypi/httptools/0.8.0/json) |
| httpx | ==0.28.1 | declared | BSD License | [version metadata](https://pypi.org/pypi/httpx/0.28.1/json) |
| huggingface_hub | ==1.27.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/huggingface_hub/1.27.0/json) |
| idna | ==3.18 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/idna/3.18/json) |
| imagesize | ==2.0.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/imagesize/2.0.0/json) |
| iniconfig | ==2.3.0 | declared | MIT | [version metadata](https://pypi.org/pypi/iniconfig/2.3.0/json) |
| jiter | ==0.16.0 | declared | MIT | [version metadata](https://pypi.org/pypi/jiter/0.16.0/json) |
| modelscope | ==1.39.1 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/modelscope/1.39.1/json) |
| modelscope-hub | ==0.2.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/modelscope-hub/0.2.0/json) |
| multidict | ==6.7.1 | declared | Apache License 2.0 | [version metadata](https://pypi.org/pypi/multidict/6.7.1/json) |
| networkx | ==3.6.1 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/networkx/3.6.1/json) |
| numpy | ==2.3.5 | declared | BSD License | [version metadata](https://pypi.org/pypi/numpy/2.3.5/json) |
| openai | ==1.109.1 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/openai/1.109.1/json) |
| opencv-contrib-python | ==4.10.0.84 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/opencv-contrib-python/4.10.0.84/json) |
| opencv-python-headless | ==4.14.0.94 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/opencv-python-headless/4.14.0.94/json) |
| opt-einsum | ==3.3.0 | declared | MIT | [version metadata](https://pypi.org/pypi/opt-einsum/3.3.0/json) |
| packaging | ==26.3 | declared | Apache-2.0 OR BSD-2-Clause | [version metadata](https://pypi.org/pypi/packaging/26.3/json) |
| paddleocr | ==3.7.0 | declared | Apache License 2.0 | [version metadata](https://pypi.org/pypi/paddleocr/3.7.0/json) |
| paddlepaddle | ==3.3.1 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/paddlepaddle/3.3.1/json) |
| paddlex | ==3.7.2 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/paddlex/3.7.2/json) |
| pandas | ==3.0.5 | declared | BSD License | [version metadata](https://pypi.org/pypi/pandas/3.0.5/json) |
| pillow | ==12.3.0 | declared | MIT-CMU | [version metadata](https://pypi.org/pypi/pillow/12.3.0/json) |
| pluggy | ==1.6.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/pluggy/1.6.0/json) |
| prettytable | ==3.18.0 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/prettytable/3.18.0/json) |
| propcache | ==0.5.2 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/propcache/0.5.2/json) |
| protobuf | ==7.35.1 | declared | 3-Clause BSD License | [version metadata](https://pypi.org/pypi/protobuf/7.35.1/json) |
| psutil | ==7.2.2 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/psutil/7.2.2/json) |
| py-cpuinfo | ==9.0.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/py-cpuinfo/9.0.0/json) |
| pyclipper | ==1.4.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/pyclipper/1.4.0/json) |
| pycryptodome | ==3.23.0 | declared | BSD License | [version metadata](https://pypi.org/pypi/pycryptodome/3.23.0/json) |
| pydantic | ==2.13.4 | declared | MIT | [version metadata](https://pypi.org/pypi/pydantic/2.13.4/json) |
| pydantic-settings | ==2.15.0 | declared | MIT | [version metadata](https://pypi.org/pypi/pydantic-settings/2.15.0/json) |
| pydantic_core | ==2.46.4 | declared | MIT | [version metadata](https://pypi.org/pypi/pydantic_core/2.46.4/json) |
| pypdf | ==6.16.0 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/pypdf/6.16.0/json) |
| pypdfium2 | ==5.13.0 | declared | BSD-3-Clause, Apache-2.0, dependency licenses | [version metadata](https://pypi.org/pypi/pypdfium2/5.13.0/json) |
| pytest | ==8.4.2 | declared | MIT License | [version metadata](https://pypi.org/pypi/pytest/8.4.2/json) |
| pytest-asyncio | ==1.4.0 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/pytest-asyncio/1.4.0/json) |
| python-bidi | ==0.6.11 | declared | GNU Library or Lesser General Public License (LGPL) | [version metadata](https://pypi.org/pypi/python-bidi/0.6.11/json) |
| python-dateutil | ==2.9.0.post0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/python-dateutil/2.9.0.post0/json) |
| python-dotenv | ==1.2.2 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/python-dotenv/1.2.2/json) |
| python-multipart | ==0.0.32 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/python-multipart/0.0.32/json) |
| requests | ==2.34.2 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/requests/2.34.2/json) |
| ruamel.yaml | ==0.19.1 | declared | MIT License | [version metadata](https://pypi.org/pypi/ruamel.yaml/0.19.1/json) |
| safetensors | ==0.8.0 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/safetensors/0.8.0/json) |
| setuptools | ==84.0.0 | declared | MIT | [version metadata](https://pypi.org/pypi/setuptools/84.0.0/json) |
| shapely | ==2.1.2 | declared | BSD License | [version metadata](https://pypi.org/pypi/shapely/2.1.2/json) |
| six | ==1.17.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/six/1.17.0/json) |
| sniffio | ==1.3.1 | declared | Apache Software License | [version metadata](https://pypi.org/pypi/sniffio/1.3.1/json) |
| starlette | ==0.48.0 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/starlette/0.48.0/json) |
| tqdm | ==4.70.0 | declared | MPL-2.0 AND MIT | [version metadata](https://pypi.org/pypi/tqdm/4.70.0/json) |
| typing-inspection | ==0.4.4 | declared | MIT | [version metadata](https://pypi.org/pypi/typing-inspection/0.4.4/json) |
| typing_extensions | ==4.16.0 | declared | PSF-2.0 | [version metadata](https://pypi.org/pypi/typing_extensions/4.16.0/json) |
| tzdata | ==2026.3 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/tzdata/2026.3/json) |
| ujson | ==5.13.0 | declared | BSD-3-Clause AND TCL | [version metadata](https://pypi.org/pypi/ujson/5.13.0/json) |
| urllib3 | ==2.7.0 | declared | MIT | [version metadata](https://pypi.org/pypi/urllib3/2.7.0/json) |
| uvicorn | ==0.35.0 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/uvicorn/0.35.0/json) |
| watchfiles | ==1.2.0 | declared | MIT License | [version metadata](https://pypi.org/pypi/watchfiles/1.2.0/json) |
| wcwidth | ==0.8.2 | declared | MIT | [version metadata](https://pypi.org/pypi/wcwidth/0.8.2/json) |
| websockets | ==17.0.1 | declared | BSD-3-Clause | [version metadata](https://pypi.org/pypi/websockets/17.0.1/json) |
| yarl | ==1.24.5 | declared | Apache-2.0 | [version metadata](https://pypi.org/pypi/yarl/1.24.5/json) |

## Bundled assets and data

Counts refer to distinct objects grouped by filename extension. Authorship, commercial use and redistribution for individual objects remain unverified.

No matching evidence identified in the enumerated paths.

## Existing license and notice evidence

No matching evidence identified in the enumerated paths.

## Rights and release limitations

Project authorship does not establish ownership of all included materials. Where evidence is missing, commercial use, modification, attribution and redistribution terms remain unverified.

## Source-level use

Static import evidence identifies components used by the source. Where a version is unavailable the upstream link identifies the provider only.

- PIL - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/scripts/generate_endpoint_inventory_pdf.py) - [upstream](https://github.com/python-pillow/Pillow)
- cv2 - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/app/providers/ocr/paddle.py) - [upstream](https://opencv.org/license/)
- fastapi - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/app/api/dependencies/auth.py) - [upstream](https://github.com/fastapi/fastapi)
- numpy - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/app/providers/ocr/paddle.py) - [upstream](https://github.com/numpy/numpy)
- openai - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/app/providers/try_on/openai_edit.py) - [upstream](https://github.com/openai/openai-python)
- paddleocr - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/app/providers/ocr/paddle.py) - [upstream](https://github.com/PaddlePaddle/PaddleOCR)
- sqlalchemy - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/alembic/env.py) - [upstream](https://github.com/sqlalchemy/sqlalchemy)

## Public release lookup

- [Original releases](https://github.com/legworkteam/legwork_backend/releases) - No public releases returned.
- Archive namespace: no matching public tag in the release listing.

## Additional build and environment records

- [pyproject.toml](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/legwork_backend/pyproject.toml)
- [pyproject.toml](https://github.com/Sipsam/Archive/blob/4d2337853cfdfb63681350cd02fc886072966d31/legwork_backend/pyproject.toml)
- [pyproject.toml](https://github.com/Sipsam/Archive/blob/7e3d652ac4fdf2208aa3cfa00ad029ed9949cbf3/legwork_backend/pyproject.toml)

| Material | Version | Use | Recorded license | Official source |
| --- | --- | --- | --- | --- |
| alembic | >=1.16.0,<2.0.0 | declared direct | unverified | [source](https://pypi.org/project/alembic/) |
| asyncpg | >=0.30.0,<0.31.0 | declared direct | unverified | [source](https://pypi.org/project/asyncpg/) |
| bcrypt | >=4.3.0,<5.0.0 | declared direct | unverified | [source](https://pypi.org/project/bcrypt/) |
| fastapi | >=0.116.0,<0.117.0 | declared direct | unverified | [source](https://pypi.org/project/fastapi/) |
| openai | >=1.50.0,<2.0.0 | declared direct | unverified | [source](https://pypi.org/project/openai/) |
| opencv-python-headless | >=4.12.0,<5.0.0 | declared direct | unverified | [source](https://pypi.org/project/opencv-python-headless/) |
| paddleocr | >=3.2.0,<4.0.0 | declared direct | unverified | [source](https://pypi.org/project/paddleocr/) |
| paddlepaddle | >=3.2.0,<4.0.0 | declared direct | unverified | [source](https://pypi.org/project/paddlepaddle/) |
| pydantic-settings | >=2.10.0,<3.0.0 | declared direct | unverified | [source](https://pypi.org/project/pydantic-settings/) |
| pyjwt | >=2.10.0,<3.0.0 | declared direct | unverified | [source](https://pypi.org/project/pyjwt/) |
| python-multipart | >=0.0.20,<0.1.0 | declared direct | unverified | [source](https://pypi.org/project/python-multipart/) |
| sqlalchemy | >=2.0.42,<3.0.0 | declared direct | unverified | [source](https://pypi.org/project/sqlalchemy/) |
| uvicorn | >=0.35.0,<0.36.0 | declared direct | unverified | [source](https://pypi.org/project/uvicorn/) |
