# Changelog

## [4.12.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.11.0...v4.12.0) (2026-11-02)


### Features

* **ai:** add migration for out_of_scope answer basis constraint ([6633698](https://github.com/EdumyVietNam/SystemManagementModule/commit/66336984856e8531ced09c0cfe615d76b0dddd23))
* **ai:** allow out_of_scope in chat history check constraint ([c41734c](https://github.com/EdumyVietNam/SystemManagementModule/commit/c41734ce64612a450ba1d5e9e77788d9325a6a87))
* **essay:** include student and assignment details in submission responses ([40ce87b](https://github.com/EdumyVietNam/SystemManagementModule/commit/40ce87bdf2adde986dd91f3e5b6c03ea468c9422))

## [4.11.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.10.0...v4.11.0) (2026-11-01)


### Features

* add field hasEssay into course model ([ff32e16](https://github.com/EdumyVietNam/SystemManagementModule/commit/ff32e16026681270439a00bfeda3b784f91242ec))
* **course:** add proposal endpoint for subject categories ([4326c38](https://github.com/EdumyVietNam/SystemManagementModule/commit/4326c38a9a89d497bfa5efdb9ba544413cea997a))
* **course:** add proposed course repository query ([8d64105](https://github.com/EdumyVietNam/SystemManagementModule/commit/8d6410500ac4e6c3fddb7f79dfadee09ad0ccac7))


### Bug Fixes

* iform type ([c9dd8cf](https://github.com/EdumyVietNam/SystemManagementModule/commit/c9dd8cfefa0ef2ebfda6833061e5a5a051b63f0a))

## [4.10.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.9.0...v4.10.0) (2026-11-01)


### Features

* **database:** add migration for course and exam reports ([4297452](https://github.com/EdumyVietNam/SystemManagementModule/commit/42974528bc1a56b150d5e40a1b3cd550eb149041))
* **database:** add migration for course essay certification ([c104005](https://github.com/EdumyVietNam/SystemManagementModule/commit/c10400519203729d906a29c8b2f3735433f54b9f))
* **database:** add migration to allow essay assignment draft ([4cacb50](https://github.com/EdumyVietNam/SystemManagementModule/commit/4cacb50690159d274aeea4a98d3421cba3f64dbd))
* **database:** add migration to prevent concurrent pending essay submissions ([a43aec2](https://github.com/EdumyVietNam/SystemManagementModule/commit/a43aec23793f9feebab41d3cecf7ec19564191a9))
* **essay:** add course essay assignment and submission models ([abb01f4](https://github.com/EdumyVietNam/SystemManagementModule/commit/abb01f4c7f2208ea4aae282246861f1784b0ce13))
* **essay:** add course essay submission controller skeleton ([091ac86](https://github.com/EdumyVietNam/SystemManagementModule/commit/091ac864c5809da132f67571e2e4fb2cc2b09a0a))
* **essay:** add DTOs, view model and mapping for course essay assignment ([df34fc5](https://github.com/EdumyVietNam/SystemManagementModule/commit/df34fc53c0cb7a6d10b616cff312c81589bdf444))
* **essay:** add DTOs, view model and mapping for course essay submission ([845042a](https://github.com/EdumyVietNam/SystemManagementModule/commit/845042ac70a943758235ff2011da79a703b8384c))
* **essay:** add EssayGradingResult enum ([c653cd3](https://github.com/EdumyVietNam/SystemManagementModule/commit/c653cd3929800c9d15b8166687633abb1e61f36c))
* **essay:** add localization resources for course essay assignment ([6ab6edf](https://github.com/EdumyVietNam/SystemManagementModule/commit/6ab6edf788741008573abe53618ea1fb7518ac02))
* **essay:** add localization resources for course essay submission ([cbee7e2](https://github.com/EdumyVietNam/SystemManagementModule/commit/cbee7e2825b99abe56f8866fd82729990e3ae1d1))
* **essay:** configure essay entities in ApplicationDbContext ([b37de89](https://github.com/EdumyVietNam/SystemManagementModule/commit/b37de89f70c82473dd07b0c76d332198b4a698be))
* **essay:** implement course essay assignment controller endpoints ([dc5b512](https://github.com/EdumyVietNam/SystemManagementModule/commit/dc5b512d42cf295f92aca32cb2df92ec198824e7))
* **essay:** implement course essay submission controller endpoints ([c01909a](https://github.com/EdumyVietNam/SystemManagementModule/commit/c01909a8a4d804cd7a08afe138d99690c8cc5abd))
* **essay:** update CourseEssayAssignment model to support drafts ([f9e8184](https://github.com/EdumyVietNam/SystemManagementModule/commit/f9e8184cbf7b8f51c17d1e8158a0de431a4f2dd6))
* **report:** add Report entity model ([2cbcc51](https://github.com/EdumyVietNam/SystemManagementModule/commit/2cbcc5117db6089c1a193337fcbdb75d3e177d49))
* **report:** add ReportStatus enum ([f1af4dd](https://github.com/EdumyVietNam/SystemManagementModule/commit/f1af4dd486db8bf35273a65b98f4197aa59278aa))
* **report:** configure Report entity in ApplicationDbContext ([c30f601](https://github.com/EdumyVietNam/SystemManagementModule/commit/c30f601c4727b6a2a54cee85870e3b413e052f54))
* **report:** implement course and exam reporting APIs with admin resolution ([878f509](https://github.com/EdumyVietNam/SystemManagementModule/commit/878f5095f0355217d42585f19b5fc9431d867e24))

## [4.9.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.8.0...v4.9.0) (2026-10-28)


### Features

* **voucher:** add voucher grant campaign result endpoints ([dec1dd7](https://github.com/EdumyVietNam/SystemManagementModule/commit/dec1dd783fbb75482c756b1b4220c72618323a40))
* **voucher:** allow regranting after revoked grant ([82fdcc4](https://github.com/EdumyVietNam/SystemManagementModule/commit/82fdcc479118cf2a72b9196c29c7413233e98e46))
* **voucher:** support multiple grants per user and voucher ([7d33973](https://github.com/EdumyVietNam/SystemManagementModule/commit/7d33973c9e53faf43db21214a7602ce6fa6c2b52))


### Bug Fixes

* **voucher:** map campaign results to latest grant ([95a26a6](https://github.com/EdumyVietNam/SystemManagementModule/commit/95a26a67b273edf337eea6988b00f4d42315983c))
* **voucher:** revoke used grants and validate active grant ([070645d](https://github.com/EdumyVietNam/SystemManagementModule/commit/070645d371d9a1e7c07c297b81994ac02dff6728))


### Performance Improvements

* **voucher:** skip user load without keyword filter ([e7befe1](https://github.com/EdumyVietNam/SystemManagementModule/commit/e7befe17b36497889f853aec7132f39c6e2a7bd4))

## [4.8.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.7.0...v4.8.0) (2026-10-27)


### Features

* **voucher:** add voucher grant campaign DTOs and view models ([57aaed8](https://github.com/EdumyVietNam/SystemManagementModule/commit/57aaed8b35748ef0c6da383d0f902f58e1462a9c))
* **voucher:** expose voucher grant campaign endpoints ([af9d9e8](https://github.com/EdumyVietNam/SystemManagementModule/commit/af9d9e8b3d01cb4b5e65c9242842d69bfe9c8981))


### Bug Fixes

* authorize policy for get voucher detail ([bc95b2b](https://github.com/EdumyVietNam/SystemManagementModule/commit/bc95b2b74d3c11b93e9ea791c6a29b813fd6392b))
* **voucher:** secure user voucher detail access with ownership validation ([8c1e881](https://github.com/EdumyVietNam/SystemManagementModule/commit/8c1e881a94680b928d9f1f45588d101a646387c0))

## [4.7.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.6.0...v4.7.0) (2026-10-27)


### Features

* **ai:** add AI repositories and services ([e3cf641](https://github.com/EdumyVietNam/SystemManagementModule/commit/e3cf641d29ce9fb5b4fb502d7ed964112ce6538c))
* **chat:** add conversation service ([6888478](https://github.com/EdumyVietNam/SystemManagementModule/commit/68884789baf45e3283d88154e0cc9d26f4c2aa8a))
* **enrollment:** add cart endpoints ([1574e03](https://github.com/EdumyVietNam/SystemManagementModule/commit/1574e03cb95ea8a0bfb5fa613069db8aaa3c0964))
* **enrollment:** add section completion repository and service ([2ba058e](https://github.com/EdumyVietNam/SystemManagementModule/commit/2ba058e35f1afe8a826982816c8006ebb7ec512d))
* **notification:** add outbox repository and service ([8143715](https://github.com/EdumyVietNam/SystemManagementModule/commit/81437159dc75c11adb635de50d0301a830f6fa2a))
* **payment:** add order item repository and service ([10eeba3](https://github.com/EdumyVietNam/SystemManagementModule/commit/10eeba3579beeb041c4322049562d62b4d438271))
* **voucher:** add bulk grant engine ([9f1fb93](https://github.com/EdumyVietNam/SystemManagementModule/commit/9f1fb930d954380bc27b96066dd4cab25eb71d57))
* **voucher:** add bulk revoke for voucher grants ([fda1563](https://github.com/EdumyVietNam/SystemManagementModule/commit/fda1563de2ab7a8231f39e9b661b977fe78582fc))
* **voucher:** add voucher grant rules repository and service ([a79cda8](https://github.com/EdumyVietNam/SystemManagementModule/commit/a79cda8eff965c81f34e75270d9b1b078a9ab53b))
* **voucher:** add voucher repositories and services ([93546d5](https://github.com/EdumyVietNam/SystemManagementModule/commit/93546d5175365a8467949fda855afd147a937272))
* **voucher:** add voucher request DTOs and view models ([468cc2d](https://github.com/EdumyVietNam/SystemManagementModule/commit/468cc2d557d07e7610c267bb74f5969f3bce8113))
* **voucher:** expose bulk grant endpoint ([64d2dd4](https://github.com/EdumyVietNam/SystemManagementModule/commit/64d2dd48914a34fb8d722fbb58ff274250ba6e49))
* **voucher:** expose voucher grant rules endpoints ([e2186d9](https://github.com/EdumyVietNam/SystemManagementModule/commit/e2186d9a65f0cbfd5a994e2ecd65e8ab6695e396))
* **voucher:** implement voucher management endpoints ([e88d1e6](https://github.com/EdumyVietNam/SystemManagementModule/commit/e88d1e63977f36e6091cec3e1416f7d032b560d0))
* **voucher:** validate voucher for checkout ([7cc06c8](https://github.com/EdumyVietNam/SystemManagementModule/commit/7cc06c8a6ebb702dbe1af7c002dbebd5936ec884))


### Bug Fixes

* **voucher:** make voucher grant migration idempotent ([0e4d213](https://github.com/EdumyVietNam/SystemManagementModule/commit/0e4d2130e2360e3e19ad960bba0f86a766ce2759))

## [4.6.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.5.0...v4.6.0) (2026-10-27)


### Features

* **ai:** add AI index status service ([a024ea9](https://github.com/EdumyVietNam/SystemManagementModule/commit/a024ea9f536538c302a05134aea1d3905a174ef9))
* **ai:** add assistant readiness service ([fa1a9f3](https://github.com/EdumyVietNam/SystemManagementModule/commit/fa1a9f3394fedcdba5124313a000b92570c25ea9))
* **ai:** add chat session and history schema ([6917066](https://github.com/EdumyVietNam/SystemManagementModule/commit/6917066852b69edd1fdc66e16ea2936a0e778bd2))
* **ai:** add course assistant history endpoint ([1314eeb](https://github.com/EdumyVietNam/SystemManagementModule/commit/1314eeb5bfd33c4b32a009e967ff9f67c6319698))
* **ai:** add course reindex backfill service ([c9aaa25](https://github.com/EdumyVietNam/SystemManagementModule/commit/c9aaa2515b15b04da30038da347dcd2c7e29af17))
* **ai:** add course reindex outbox entity ([7a77c1a](https://github.com/EdumyVietNam/SystemManagementModule/commit/7a77c1af00f8281bb4ca34efc0e84eeb9846d96d))
* **ai:** expose admin AI index status endpoints ([75ab512](https://github.com/EdumyVietNam/SystemManagementModule/commit/75ab51282e7a593d8aae2c004f9083c7d576764a))
* **ai:** expose admin reindex backfill endpoint ([10165e0](https://github.com/EdumyVietNam/SystemManagementModule/commit/10165e078c6e86d73786eec8035091f49d591185))
* **ai:** expose assistant readiness endpoint ([ffd2c59](https://github.com/EdumyVietNam/SystemManagementModule/commit/ffd2c59862049e9e116edf200f32de1475485682))
* **ai:** map reindex outbox and add migration ([e814b9a](https://github.com/EdumyVietNam/SystemManagementModule/commit/e814b9a2432fa2ee9ddb43dd904cf37ba5c1b8a0))


### Bug Fixes

* **ai:** normalize index unavailable error code ([18ab57e](https://github.com/EdumyVietNam/SystemManagementModule/commit/18ab57ec01a9252d9919c1d9705a92f1000a5fe2))
* đơn giản hóa luồn voucher ([c10f288](https://github.com/EdumyVietNam/SystemManagementModule/commit/c10f28888181d649225dfa1af6415814b9794486))

## [4.5.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.4.0...v4.5.0) (2026-10-26)


### Features

* **ai:** add AIModule HTTP client with error mapping ([f9688dd](https://github.com/EdumyVietNam/SystemManagementModule/commit/f9688dd482dda4dcb8902e54f2ac597b86173d70))
* **ai:** add assistant DTOs and module configuration ([0b924f9](https://github.com/EdumyVietNam/SystemManagementModule/commit/0b924f9b23f6914aed711f83c9efcef5cc35a9fd))
* **ai:** add course assistant access checks and orchestration ([97de4a1](https://github.com/EdumyVietNam/SystemManagementModule/commit/97de4a1c5782aff825b60fe0168a116494772957))
* **ai:** expose course assistant endpoint and configuration ([4915a2e](https://github.com/EdumyVietNam/SystemManagementModule/commit/4915a2e6630e43cb22236ed1caec21f2b8efbc05))
* **voucher:** add grant, usage and audit domain models ([83c05aa](https://github.com/EdumyVietNam/SystemManagementModule/commit/83c05aa0eb3edbf0eec3122881f7d698416747af))
* **voucher:** map grant schema and add migration ([a473eb5](https://github.com/EdumyVietNam/SystemManagementModule/commit/a473eb5e5da556ba83a639a12fe79197d6ceaaa8))


### Performance Improvements

* **dashboard:** aggregate instructor content metrics with dictionaries ([ed2f89c](https://github.com/EdumyVietNam/SystemManagementModule/commit/ed2f89c625dbcdc6d8bee780eb2bf45f69593e89))

## [4.4.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.3.1...v4.4.0) (2026-10-20)


### Features

* **ai:** add pgvector RAG schema and migration ([a6da6e3](https://github.com/EdumyVietNam/SystemManagementModule/commit/a6da6e3afa434e92dd36f58dd45a0ac9e452686e))


### Performance Improvements

* **system:** optimize category trees and eliminate cyclic references ([758d415](https://github.com/EdumyVietNam/SystemManagementModule/commit/758d415f2274c1f63d8691ca61edaf7c2a6132ee))

## [4.3.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.3.0...v4.3.1) (2026-10-14)


### Bug Fixes

* **api:** correct pagination for normalized search ([d4653fb](https://github.com/EdumyVietNam/SystemManagementModule/commit/d4653fb57d92b0a5ae8e0518ae52f099a16d9ce4))


### Performance Improvements

* **services:** optimize queries with deferred execution ([c56553a](https://github.com/EdumyVietNam/SystemManagementModule/commit/c56553acb16805d3ff68a92c6b3fb66ee2d0a20d))

## [4.3.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.2.0...v4.3.0) (2026-10-12)


### Features

* add instructor overview DTO and service contract ([af991fb](https://github.com/EdumyVietNam/SystemManagementModule/commit/af991fb55d2dfa4ee5b63c2100a75d810f8d0f45))
* add instructor overview service ([7e26114](https://github.com/EdumyVietNam/SystemManagementModule/commit/7e261146d659abdf58ae5fc352e5c89916a9163a))
* expose public instructor overview endpoint ([d13f95c](https://github.com/EdumyVietNam/SystemManagementModule/commit/d13f95c6bbd413703bb689969b383ed1eaf18699))
* **instructors:** expose total students and reviews in public overview ([d333665](https://github.com/EdumyVietNam/SystemManagementModule/commit/d3336654f557f5032a2858364f5b28dd00967d83))


### Bug Fixes

* bổ sung thêm đánh giá trung bình ([2a516c7](https://github.com/EdumyVietNam/SystemManagementModule/commit/2a516c7597070b0ec97f78d2ee41c8e12ee1c814))

## [4.2.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.1.1...v4.2.0) (2026-10-11)


### Features

* add user description ([567cd5b](https://github.com/EdumyVietNam/SystemManagementModule/commit/567cd5bca931cae9e2825e2448786ffbd765110d))


### Bug Fixes

* **profile:** include description in current profile response ([ee2144f](https://github.com/EdumyVietNam/SystemManagementModule/commit/ee2144f0fda3a914c6f232c62bd2f908297403f8))
* update profilereq ([f79d896](https://github.com/EdumyVietNam/SystemManagementModule/commit/f79d896fc22cb9f628d100a40e561985197a2b02))

## [4.1.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.1.0...v4.1.1) (2026-10-10)


### Bug Fixes

* đảm bảo 1 người chỉ đánh giá 1 lần ([963213a](https://github.com/EdumyVietNam/SystemManagementModule/commit/963213a9efec156f1ef32723ac61e455bb4e3c92))

## [4.1.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v4.0.0...v4.1.0) (2026-10-09)


### Features

* add seed enpoint ([b56fa7f](https://github.com/EdumyVietNam/SystemManagementModule/commit/b56fa7ff72e4a778b0d1b644eab768acc34a3fd1))
* **chat:** close hub on auth expiration ([e8a7003](https://github.com/EdumyVietNam/SystemManagementModule/commit/e8a700300da8f00aafc49476b281f58970369a6a))
* restructor exam category ([fa3a59f](https://github.com/EdumyVietNam/SystemManagementModule/commit/fa3a59f2584994a8c10442b0e3678f36e4a2f12a))


### Bug Fixes

* **chat:** allow zero forward cursor for message paging ([510f15c](https://github.com/EdumyVietNam/SystemManagementModule/commit/510f15c609e986b5c4c00f5a4b73f0f2e6662081))
* **chat:** return structured send-disabled error response ([eeb1de6](https://github.com/EdumyVietNam/SystemManagementModule/commit/eeb1de6cf454695e02154a8cb4bfecc99327a4d4))
* **chat:** scope advisory lock to PostgreSQL provider ([f9c96db](https://github.com/EdumyVietNam/SystemManagementModule/commit/f9c96db3543890991111e966cb680af4b633dd51))
* optimize chat flow ([1b20654](https://github.com/EdumyVietNam/SystemManagementModule/commit/1b20654facf2e1d5255f0cedf4b365464fba8ac9))

## [4.0.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.18.0...v4.0.0) (2026-10-07)


### ⚠ BREAKING CHANGES

* Chuyển sang giai đoạn cập nhật và bảo trì

### Features

* add field HasCertificate column in course entity ([16f3bf9](https://github.com/EdumyVietNam/SystemManagementModule/commit/16f3bf93f32e8ece96cd70d15609be8e1aeef86a))
* Chuyển sang giai đoạn cập nhật và bảo trì ([3fbed02](https://github.com/EdumyVietNam/SystemManagementModule/commit/3fbed025291227d93cc395b656838488126acce8))


### Bug Fixes

* remove unique index in exam attemp ([8e0db51](https://github.com/EdumyVietNam/SystemManagementModule/commit/8e0db51553f5ca6271ac8cb201fdffbc01bc3f6a))

## [3.18.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.17.0...v3.18.0) (2026-10-01)


### Features

* update db to tracking personal progress ([1f2dec4](https://github.com/EdumyVietNam/SystemManagementModule/commit/1f2dec4567daa8fd3a46997ca412c604c134e4a0))

## [3.17.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.16.0...v3.17.0) (2026-09-27)


### Features

* add payment order item snapshot entity ([824b4e5](https://github.com/EdumyVietNam/SystemManagementModule/commit/824b4e510019565ada733186e2036b7201d8322d))
* configure payment order item persistence ([22e84c7](https://github.com/EdumyVietNam/SystemManagementModule/commit/22e84c763ea1ff2fe064cd3f78964bac21fe494e))

## [3.16.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.15.0...v3.16.0) (2026-09-26)


### Features

* add exam review workflow fields ([e2f9a53](https://github.com/EdumyVietNam/SystemManagementModule/commit/e2f9a536fcaa582337b10b5ca08dc73f1a8811bb))


### Bug Fixes

* restrict exam-question delete behavior ([19e8f05](https://github.com/EdumyVietNam/SystemManagementModule/commit/19e8f05c999505fbd6b16ef96e345082f3c837c9))

## [3.15.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.14.0...v3.15.0) (2026-09-25)


### Features

* add course review workflow and lesson metadata ([4b10d4a](https://github.com/EdumyVietNam/SystemManagementModule/commit/4b10d4a0ae0d95beaae9e38570ff904acb3ffa12))


### Bug Fixes

* frontend local cors origin configuration ([3afd2f1](https://github.com/EdumyVietNam/SystemManagementModule/commit/3afd2f1dee25b55252a310397ccab4bcd1502536))
* use pending review status in dashboard counts ([27bd4c4](https://github.com/EdumyVietNam/SystemManagementModule/commit/27bd4c47b9a7112d3e8d4c737129be06a7272573))

## [3.14.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.13.0...v3.14.0) (2026-09-25)


### Features

* add admin dashboard data ([cc2ad38](https://github.com/EdumyVietNam/SystemManagementModule/commit/cc2ad388f59aad830f84658be029f785aa3e2f65))
* add province and ward seed data ([e5c3ae5](https://github.com/EdumyVietNam/SystemManagementModule/commit/e5c3ae55b465e32ba2cabb38a188c05b8b843ee0))
* add province seed endpoint with upsert ([cde3d14](https://github.com/EdumyVietNam/SystemManagementModule/commit/cde3d14adcb7e8b18b0cf72a502662f2b4a19b28))
* add Vietnamese string helper for accent-insensitive search ([9e76af1](https://github.com/EdumyVietNam/SystemManagementModule/commit/9e76af1f2da1c9a2ce8ccbced672a94f23998785))
* instructor api ([d258eb8](https://github.com/EdumyVietNam/SystemManagementModule/commit/d258eb810f4599e55fb2eeb57b5d48f69ba3ae11))


### Bug Fixes

* apply accent-insensitive search in controllers ([a935a2b](https://github.com/EdumyVietNam/SystemManagementModule/commit/a935a2baa9ff1627718fdd54755604a52b63474c))
* apply accent-insensitive search in services ([89962c7](https://github.com/EdumyVietNam/SystemManagementModule/commit/89962c7c0c3626a5d207782ba7bf3a12f774fc7d))
* check duplicate code with normalized comparison ([635ff28](https://github.com/EdumyVietNam/SystemManagementModule/commit/635ff28d81dd238b5363e0bedcb04eac17785f82))
* ci ([eee123c](https://github.com/EdumyVietNam/SystemManagementModule/commit/eee123c54f92c4a1655c135a28d67a47fd18116d))
* refactor policy authorize for seed province ([886d359](https://github.com/EdumyVietNam/SystemManagementModule/commit/886d359bfd54166026399c351b9f687120acf79a))
* trả về đúng total record cho hệ thống ([9564c25](https://github.com/EdumyVietNam/SystemManagementModule/commit/9564c25a6b8a8e4ead90f8f195c05f0132340a35))
* trigger workflow ([abd994f](https://github.com/EdumyVietNam/SystemManagementModule/commit/abd994fa12549754d06d0da50dc6388d66c759e8))

## [3.13.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.12.0...v3.13.0) (2026-09-21)


### Features

* add GetStoragePath and support public URL in SupabaseService ([4205a76](https://github.com/EdumyVietNam/SystemManagementModule/commit/4205a76ec4cccd04d75357745e8efc7c0e5fb82a))

## [3.12.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.11.0...v3.12.0) (2026-09-21)


### Features

* add pagination ViewModels and GetPagination interface for InstructorRequest ([a708246](https://github.com/EdumyVietNam/SystemManagementModule/commit/a708246ba4f46999335d942982dd560b8180c0d7))
* implement GetPagination with related data mapping in InstructorRequestService ([b1bf63a](https://github.com/EdumyVietNam/SystemManagementModule/commit/b1bf63a59ddeabbd28d4f63bb490f3147ae34fe4))


### Bug Fixes

* unify sorting to OrderByDescending(CreatedAt) then Id in CourseController ([25b7ff6](https://github.com/EdumyVietNam/SystemManagementModule/commit/25b7ff6557e53470aee37ddb7c70c210a04d68b7))
* unify sorting to OrderByDescending(CreatedAt) then Id in repository and services ([608a5f5](https://github.com/EdumyVietNam/SystemManagementModule/commit/608a5f56205be8fe64f4a039c15db466fbacc760))

## [3.11.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.10.0...v3.11.0) (2026-09-20)


### Features

* add JobController for tracking job progress with localization ([9d68587](https://github.com/EdumyVietNam/SystemManagementModule/commit/9d68587063baaee3ee3ab33ea423cc26a7db8f25))


### Bug Fixes

* add FromForm attribute and fix document validation in ProfileController ([e20b106](https://github.com/EdumyVietNam/SystemManagementModule/commit/e20b1061944ad7caa30391cb5c729b5434485839))
* quote SQL column alias Value in ReferenceChecker ([676eb20](https://github.com/EdumyVietNam/SystemManagementModule/commit/676eb2013c449f89dc7b5369115fff4f1a3781c2))
* remove FromForm attribute from file parameter in UploadDocument ([d38469e](https://github.com/EdumyVietNam/SystemManagementModule/commit/d38469e8eaf0b5efe077e517e13900e6498eead2))
* revert GetAll filter to != Deleted for CatInstructorApplicationRequirement ([cd0c23e](https://github.com/EdumyVietNam/SystemManagementModule/commit/cd0c23e022a296256af9292803e406e389330edb))
* revert GetAll filter to == Active for CatInstructorApplicationRequirement ([436b0ee](https://github.com/EdumyVietNam/SystemManagementModule/commit/436b0eedd4541dc888413038b2267d66b49d6267))

## [3.10.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.9.0...v3.10.0) (2026-09-20)


### Features

* add CatLevel CRUD endpoint with DTO, ViewModel, and localization resources ([5aea44c](https://github.com/EdumyVietNam/SystemManagementModule/commit/5aea44c576a4aac568613759badeb6121927277f))

## [3.9.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.8.1...v3.9.0) (2026-09-20)


### Features

* add GET /profile/current endpoint returning authenticated user profile ([83b1975](https://github.com/EdumyVietNam/SystemManagementModule/commit/83b197511a80bd4aab27992ac306e89a7d7a3076))

## [3.8.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.8.0...v3.8.1) (2026-09-20)


### Bug Fixes

* add . ([daa7bce](https://github.com/EdumyVietNam/SystemManagementModule/commit/daa7bcee9fa787d223879f52160fe3987984e25b))
* error import in userService, replace repository to service ([21516cf](https://github.com/EdumyVietNam/SystemManagementModule/commit/21516cff560a2bb2191d00be20e18edefada8861))

## [3.8.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.7.1...v3.8.0) (2026-09-20)


### Features

* add ExamEnrollment repository and service layer ([7f60e03](https://github.com/EdumyVietNam/SystemManagementModule/commit/7f60e03c7f1ed1dd6553e96b0534722e1596e099))
* add profile dashboard feature with GET /profile/dashboard endpoint ([9d79016](https://github.com/EdumyVietNam/SystemManagementModule/commit/9d79016be386d8b48e119f5203deb163b38330c0))

## [3.7.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.7.0...v3.7.1) (2026-09-20)


### Bug Fixes

* typo variable ([58789d0](https://github.com/EdumyVietNam/SystemManagementModule/commit/58789d04e9906ca86a8756daaf8527a3948f679a))

## [3.7.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.6.2...v3.7.0) (2026-09-20)


### Features

* add instuctor requirement controller ([d12fcc6](https://github.com/EdumyVietNam/SystemManagementModule/commit/d12fcc655b801bcb0a5dcfa8145181153f1f7667))

## [3.6.2](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.6.1...v3.6.2) (2026-09-17)


### Bug Fixes

* role ([a9c9373](https://github.com/EdumyVietNam/SystemManagementModule/commit/a9c9373273fa7ee0218460942c2b0cdefeb6ca10))

## [3.6.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.6.0...v3.6.1) (2026-09-15)


### Bug Fixes

* **profile:** remove [FromForm] from UploadDocument to fix Swagger generation ([ba2ae6d](https://github.com/EdumyVietNam/SystemManagementModule/commit/ba2ae6da4d8797736916fbc94bf1a6876ff3d040))

## [3.6.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.5.0...v3.6.0) (2026-09-13)


### Features

* add chat contracts ([f3650cb](https://github.com/EdumyVietNam/SystemManagementModule/commit/f3650cb6651f559a1bd2319af45ecf2826ebfe5b))
* add entity-based chat repositories ([53edc22](https://github.com/EdumyVietNam/SystemManagementModule/commit/53edc224613c43521da7d36499f58cb790390fde))
* expose chat API ([12f8741](https://github.com/EdumyVietNam/SystemManagementModule/commit/12f8741040baa0c00d0de43301e63ea2a8cf533b))
* implement chat service ([0753dfe](https://github.com/EdumyVietNam/SystemManagementModule/commit/0753dfedb893780f6480c5000ad0e1b3e230a71a))
* **notification:** add UserNotification controller with basic endpoints ([104e830](https://github.com/EdumyVietNam/SystemManagementModule/commit/104e830d4cafb3ace338d6db2c73846c646e3e4d))
* **notification:** add UserNotification controller with batch mark-as-read ([2d3957d](https://github.com/EdumyVietNam/SystemManagementModule/commit/2d3957d01f6c64b287fb52731537969aeee23290))
* **profile:** add user document upload via job queue ([27e2568](https://github.com/EdumyVietNam/SystemManagementModule/commit/27e2568c3b14869d4b9beac4738fba5242928194))
* update chat persistence model ([f72cbdc](https://github.com/EdumyVietNam/SystemManagementModule/commit/f72cbdccaffcd4f28e32a0c380b2d880a327dbc9))

## [3.5.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.4.0...v3.5.0) (2026-09-09)


### Features

* implement role ([8724e82](https://github.com/EdumyVietNam/SystemManagementModule/commit/8724e8201aa6cccb8cb0cd9aaefd29e0b302dafc))


### Bug Fixes

* **automap:** add missing AutoMapper mappings for catalog controllers ([7f9e3ab](https://github.com/EdumyVietNam/SystemManagementModule/commit/7f9e3ab36dae907f073746d4b7c488ac0dc3ab9e))

## [3.4.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.3.0...v3.4.0) (2026-09-06)


### Features

* add ExamCategoryId FK linking Exam to CAT_ExamCategory ([532990e](https://github.com/EdumyVietNam/SystemManagementModule/commit/532990e12c55cb684122297b55b0438554a69da4))
* add lib for generate pfd certificate ([8a66937](https://github.com/EdumyVietNam/SystemManagementModule/commit/8a669376dd78c2fcf75308427e25512bb065a215))
* add lib for generate pfd certificate ([2b86fad](https://github.com/EdumyVietNam/SystemManagementModule/commit/2b86fad3a5e3a2a4957174bb3861bfb718f2e1b0))

## [3.3.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.2.0...v3.3.0) (2026-09-01)


### Features

* **CatNotificationType:** add base crud ([b16ce84](https://github.com/EdumyVietNam/SystemManagementModule/commit/b16ce841e60c9aae8a18edcf0fd5ac14b218d54d))

## [3.2.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.1.1...v3.2.0) (2026-09-01)


### Features

* add model design for chat ([4d5a061](https://github.com/EdumyVietNam/SystemManagementModule/commit/4d5a061d774a635ae2cbf6e7fa7c3a685209543f))
* **notification:** add models for service notify ([4bf5c46](https://github.com/EdumyVietNam/SystemManagementModule/commit/4bf5c46517f2e5d5098436a0726e42a2c52b50d1))
* **notification:** add models for service notify ([8773ba3](https://github.com/EdumyVietNam/SystemManagementModule/commit/8773ba3b529b7d68ca3e607d12862d220359a588))
* **notify:** signalR configuratio ([771853b](https://github.com/EdumyVietNam/SystemManagementModule/commit/771853b5319dafa29a4bfe6ab27208a19bba62cf))

## [3.1.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.1.0...v3.1.1) (2026-08-29)


### Bug Fixes

* date time type doesn't match between mmysql and postgresql ([6d8215b](https://github.com/EdumyVietNam/SystemManagementModule/commit/6d8215b10b7127ae220b0953ab8427028df4bfc7))

## [3.1.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.0.3...v3.1.0) (2026-08-29)


### Features

* add new database table business ([d81284c](https://github.com/EdumyVietNam/SystemManagementModule/commit/d81284c7d6d726f23dec607c43bcf272640a0db8))
* apply business status ([c167893](https://github.com/EdumyVietNam/SystemManagementModule/commit/c167893ef14a2d1d720e580970621de4f6445685))
* apply new migration ([940df7a](https://github.com/EdumyVietNam/SystemManagementModule/commit/940df7a1a6039eabeeb9a54b36de5c987c1d6c22))


### Bug Fixes

* connection reference ([757d6f3](https://github.com/EdumyVietNam/SystemManagementModule/commit/757d6f326d88525b175f8922219463cdf5fd164a))
* entity package ([8dfdb17](https://github.com/EdumyVietNam/SystemManagementModule/commit/8dfdb1723a0f4ec280f0c3eed684ed577760d8b8))
* syntax postgres sql ([7eae71d](https://github.com/EdumyVietNam/SystemManagementModule/commit/7eae71df479deb3d49382b3b7a84b6a113f09ea2))

## [3.0.3](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.0.2...v3.0.3) (2026-08-28)


### Bug Fixes

* comment addserver and configure swaggerroute for nginx proxy ([a74504e](https://github.com/EdumyVietNam/SystemManagementModule/commit/a74504effb31895f44736d2564c90af50d14e251))

## [3.0.2](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.0.1...v3.0.2) (2026-08-28)


### Bug Fixes

* add icu-data-full for globalization and configure swagger for nginx ([c672c26](https://github.com/EdumyVietNam/SystemManagementModule/commit/c672c269bafcc8bea9e83b27010b0d256cf06138))

## [3.0.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v3.0.0...v3.0.1) (2026-08-28)


### Bug Fixes

* retrigger wf ([82c662d](https://github.com/EdumyVietNam/SystemManagementModule/commit/82c662d285e666637ed7b28a261d5e4912a1c944))

## [3.0.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v2.5.0...v3.0.0) (2026-08-28)


### ⚠ BREAKING CHANGES

* migrate to postgresql

### Features

* **auth:** use AuthorizePolicies constants for role policies ([9fbdd43](https://github.com/EdumyVietNam/SystemManagementModule/commit/9fbdd43ec454e98b12eea68b284973351ae6d2e6))
* configuration for prefix routing ([9272d63](https://github.com/EdumyVietNam/SystemManagementModule/commit/9272d63875f9e0a7fae75f912d13ab5ef0c642ed))
* configure role-based authorization middleware ([f760bbd](https://github.com/EdumyVietNam/SystemManagementModule/commit/f760bbddbaa520ae78b298062278c293b21b9a4e))
* migrate to postgresql ([bf1ecdc](https://github.com/EdumyVietNam/SystemManagementModule/commit/bf1ecdc6b64c3bbc20535b8f9a7f163db303fe1e))
* **payment:** add migration for payment entities ([e4613ca](https://github.com/EdumyVietNam/SystemManagementModule/commit/e4613ca83a63913d1ee2772c684e5aaf3fd69173))
* **payment:** add payment order entities and voucher/enrollment links ([26d4683](https://github.com/EdumyVietNam/SystemManagementModule/commit/26d4683bc806069ef394aaa6a33315fda20f1316))


### Bug Fixes

* allow check health anonymous ([942dc85](https://github.com/EdumyVietNam/SystemManagementModule/commit/942dc859bba8e0d14f605b99ac13c579535103df))
* alow display swagger at production enviroment ([f020a68](https://github.com/EdumyVietNam/SystemManagementModule/commit/f020a68e09b9608484ad09f31916057a66ee3245))
* aspnet:8.0-alpine doesn't support culture ([f3c9dff](https://github.com/EdumyVietNam/SystemManagementModule/commit/f3c9dff47ff74b0a27d34418f1c7830a2d3caa6c))
* configuration dev setting ([bc6df68](https://github.com/EdumyVietNam/SystemManagementModule/commit/bc6df6887db517dec0e1290fb6aa06fd1460c78b))
* **program.cs:** update api prefix and typo function db connection ([5096269](https://github.com/EdumyVietNam/SystemManagementModule/commit/509626980cc1a66339789a4e6f747fb293c62027))
* **reference-checker:** sync syntax from mysql to postgres ([466f9e3](https://github.com/EdumyVietNam/SystemManagementModule/commit/466f9e3e332e355f042e91e7bdc96881a35ed836))

## [2.5.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v2.4.0...v2.5.0) (2026-08-03)


### Features

* **exam:** add standalone selling and lesson binding ([9ed2a9b](https://github.com/EdumyVietNam/SystemManagementModule/commit/9ed2a9b516ceda3b49bd7d52b67f73e2a00aebd9))
* **exam:** enforce unique attempt answers, drop essay type ([68727e0](https://github.com/EdumyVietNam/SystemManagementModule/commit/68727e064759b876e8d1a89f614864404d6bc22e))


### Bug Fixes

* **exam:** remove dead VM fields and align detail filter ([e763551](https://github.com/EdumyVietNam/SystemManagementModule/commit/e76355182954c7e499365ecc1730bfcaf4884a12))

## [2.4.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v2.3.0...v2.4.0) (2026-08-02)


### Features

* **course:** add repositories and services for course sections, lessons, and resources ([d248fdf](https://github.com/EdumyVietNam/SystemManagementModule/commit/d248fdfcec6c4397af9ecfb8f317171a8e4fda46))


### Bug Fixes

* **profile:** add missing error_handling_restore_references localization ([7ed7385](https://github.com/EdumyVietNam/SystemManagementModule/commit/7ed7385521c1d1acf2ffc768cca786cd64c0e9c1))

## [2.3.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v2.2.0...v2.3.0) (2026-08-01)


### Features

* **sys-module:** implement read and soft delete for exam ([3eef652](https://github.com/EdumyVietNam/SystemManagementModule/commit/3eef65294f74d29e5c8d593a0787cb2cc9cc253b))


### Bug Fixes

* ignore unused register consummer ([eb25790](https://github.com/EdumyVietNam/SystemManagementModule/commit/eb257905a176a01a20d2a5bf1527c1ed7b2f9d82))

## [2.2.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v2.1.0...v2.2.0) (2026-07-31)


### Features

* **CourseManagement:** implement Course API and ViewModels ([0625724](https://github.com/EdumyVietNam/SystemManagementModule/commit/06257240cebeb9acde9e00a31fcb8a5789784ae2))
* **system:** apply background job processing for avatar upload ([fc0344f](https://github.com/EdumyVietNam/SystemManagementModule/commit/fc0344ff27931536ea0be1a6fdfe2cd1e34c7b11))

## [2.1.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v2.0.0...v2.1.0) (2026-07-26)


### Features

* add repository and service layers for Course, Exam, Voucher entities ([7126ea9](https://github.com/EdumyVietNam/SystemManagementModule/commit/7126ea956af99ca53530c89663624f17973dfaec))
* **ProfileController:** add restore endpoint and update timestamp in delete endpoint ([9bca0ac](https://github.com/EdumyVietNam/SystemManagementModule/commit/9bca0ac7eba50477dcfbc29a9cd318e19fb7b98a))
* **system-management:** migrate delete user endpoint and implement cascading disable ([7dccf5f](https://github.com/EdumyVietNam/SystemManagementModule/commit/7dccf5fa28f082667493bf6aa60b7576aaed7e20))

## [2.0.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.11.0...v2.0.0) (2026-07-21)


### ⚠ BREAKING CHANGES

* define core entities

### Features

* define core entities ([145f505](https://github.com/EdumyVietNam/SystemManagementModule/commit/145f505a6f5d548c86132054a717bd0290009b13))

## [1.11.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.10.0...v1.11.0) (2026-07-19)


### Features

* add Presentation.Common assembly scanning to Autofac CommonModule ([1ede0ff](https://github.com/EdumyVietNam/SystemManagementModule/commit/1ede0ff90f156469d76e7a91c44f51463927f964))
* Hoàn thành CRUD API cho các module Course, Document và Exam (Category & Type) ([e621387](https://github.com/EdumyVietNam/SystemManagementModule/commit/e621387f74813e879f35362f46358acfdec898e1))
* implement Avatar endpoint with image processing and Supabase upload ([017fa8f](https://github.com/EdumyVietNam/SystemManagementModule/commit/017fa8f3457093b1fa6ab47151038a17178bc4dc))


### Bug Fixes

* Bổ sung 10 file Resource Localization cho các Controllers ([e7a4591](https://github.com/EdumyVietNam/SystemManagementModule/commit/e7a45918b70a46de78301a499452ea2ede42891d))
* downgrade SixLabors.ImageSharp to v3.1.11 to resolve license build error ([4c8c66b](https://github.com/EdumyVietNam/SystemManagementModule/commit/4c8c66b5939377f3464a542b7732643d71674850))

## [1.10.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.9.0...v1.10.0) (2026-07-19)


### Features

* add image processing utility with WebP conversion support ([9e7614d](https://github.com/EdumyVietNam/SystemManagementModule/commit/9e7614d4bc7557255d48df8e3f07b06687cfc30c))
* add Supabase configuration and storage service ([d6fc4f5](https://github.com/EdumyVietNam/SystemManagementModule/commit/d6fc4f5d46903c1fe47d5d35b5f665e3f4c546ed))
* integrate Supabase service into API with configuration ([e89befb](https://github.com/EdumyVietNam/SystemManagementModule/commit/e89befb965c3e2c53034b92dabb210a78b6c732c))


### Bug Fixes

* supabase public url ([c3dfc96](https://github.com/EdumyVietNam/SystemManagementModule/commit/c3dfc962f76076a29fe9ce4e2ef2f502d27f3aa4))

## [1.9.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.8.0...v1.9.0) (2026-07-18)


### Features

* add GetActive flat endpoint for GradingRule, Tag, VoucherType, InstructorAppRequirement ([d26fdd9](https://github.com/EdumyVietNam/SystemManagementModule/commit/d26fdd94aa45e4abf027d3c666009bdeb8b0fcc1))
* add GetActive tree endpoint for Occupation and SubjectCategory ([b4c130d](https://github.com/EdumyVietNam/SystemManagementModule/commit/b4c130d43799270891393238ab88ed8063ce91db))
* add missing resource files (en/vi) for all controllers ([030049e](https://github.com/EdumyVietNam/SystemManagementModule/commit/030049e38b0326c1988205b11181a2f676cd1cfb))
* add Parent/ParentId/Children to Occupation and SubjectCategory VMs, update AutoMapper ([8b66198](https://github.com/EdumyVietNam/SystemManagementModule/commit/8b6619813378757e9de830dc5b3f5a8b20286102))
* complete Profile/update endpoint with AutoMapper mapping ([2e23cfc](https://github.com/EdumyVietNam/SystemManagementModule/commit/2e23cfca9282def161462ec1680a9ae7ee0403f4))
* update CatProvinceVM hierarchy and GetActive endpoint ([91a7ed3](https://github.com/EdumyVietNam/SystemManagementModule/commit/91a7ed38ad69195efbd54372b39050e04f3734b8))

## [1.8.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.7.0...v1.8.0) (2026-07-17)


### Features

* add PR Telegram notification workflow ([841a5fe](https://github.com/EdumyVietNam/SystemManagementModule/commit/841a5fe71487f73696fe54f3ae685cd2c2ca9303))
* add resource files for OccupationController and CatProvinceController ([132c03c](https://github.com/EdumyVietNam/SystemManagementModule/commit/132c03cc0ea2d9421f72f5157718725a9499c885))
* complete CRUD endpoints for province, add xml comments for all endpoints ([673371c](https://github.com/EdumyVietNam/SystemManagementModule/commit/673371cefb2809d58cfd98e144fc5f027013aca4))
* **system-management:** implement CatSubjectCategory module and fix ReferenceChecker ([0d5dc9f](https://github.com/EdumyVietNam/SystemManagementModule/commit/0d5dc9fea6f11b02a024945f67ea58a0a6cc4f9f))
* **system-management:** implement GradingRule module ([0d440d2](https://github.com/EdumyVietNam/SystemManagementModule/commit/0d440d2a534db47d93ac93e15bdd441e16a9a4b3))
* **system-management:** implement InstructorApplicationRequirement module ([1cb4290](https://github.com/EdumyVietNam/SystemManagementModule/commit/1cb42900836f41ed066689626c0c55f8a2144211))
* **system-management:** implement Tag module ([da4d824](https://github.com/EdumyVietNam/SystemManagementModule/commit/da4d8247fb6cacd03899c94d2f7e0b3957fee6d3))
* **system-management:** implement VoucherType module ([bc29b8f](https://github.com/EdumyVietNam/SystemManagementModule/commit/bc29b8fd83dbd53dd1f4105d1ad8a92ffd18e7fe))

## [1.7.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.6.0...v1.7.0) (2026-07-14)


### Features

* add pagination for province ([00b6621](https://github.com/EdumyVietNam/SystemManagementModule/commit/00b6621ef35b51c602a2f01967ebe63d11f84870))
* declare cat province controller ([a5e1c48](https://github.com/EdumyVietNam/SystemManagementModule/commit/a5e1c48ed66bc02f33112593c1ed1d77d8101790))


### Bug Fixes

* Dependency injection for common library ([e6fd26c](https://github.com/EdumyVietNam/SystemManagementModule/commit/e6fd26cbaed69dfb370676d9a49abbd3901ec587))

## [1.6.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.5.0...v1.6.0) (2026-07-13)


### Features

* add util common reference checker ([50bc911](https://github.com/EdumyVietNam/SystemManagementModule/commit/50bc91190d7d39f2dcdcfdb2ca212fa4d1eec841))
* update swagger explan formatting ([e23025e](https://github.com/EdumyVietNam/SystemManagementModule/commit/e23025ef97221c1b0441ccfd38e305679e764d21))


### Bug Fixes

* di reference cehcker ([6b0ac2a](https://github.com/EdumyVietNam/SystemManagementModule/commit/6b0ac2a798a37a8d2fd5c4adb43fa7c4849f12ff))

## [1.5.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.4.3...v1.5.0) (2026-07-13)


### Features

* add util common reference checker ([8db9bba](https://github.com/EdumyVietNam/SystemManagementModule/commit/8db9bbabfba37cf78b761069d0d35c7e391cf0a1))
* declare occupation ([aa5db1e](https://github.com/EdumyVietNam/SystemManagementModule/commit/aa5db1e391055901890a13cbb237b33767cba821))
* handle Occupation controller ([979045c](https://github.com/EdumyVietNam/SystemManagementModule/commit/979045c0a621f7c9f6ed50eac726fd9ee4b85dd2))


### Bug Fixes

* **occupationController:** type of request ([7098581](https://github.com/EdumyVietNam/SystemManagementModule/commit/70985812fde0b1e58e5004f53e451ba8e7d90629))

## [1.4.3](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.4.2...v1.4.3) (2026-07-12)


### Bug Fixes

* align UserActionToken navigation property naming and regenerate migrations ([9f4a2e8](https://github.com/EdumyVietNam/SystemManagementModule/commit/9f4a2e8153e670892fa88addc449af1a7a8cd10c))
* đồng bộ base với authen module, sửa lỗi lệch cột ([b414836](https://github.com/EdumyVietNam/SystemManagementModule/commit/b4148364da5a13e1b6953672092948496690fa4d))

## [1.4.2](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.4.1...v1.4.2) (2026-07-12)


### Bug Fixes

* remove warn-as-error flags to match local build behavior ([f3ee5d1](https://github.com/EdumyVietNam/SystemManagementModule/commit/f3ee5d1f4afe80e3d90a2dae76c64dd73f76cc7e))

## [1.4.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.4.0...v1.4.1) (2026-07-12)


### Bug Fixes

* update CI workflow to use correct API project name ([2eb530e](https://github.com/EdumyVietNam/SystemManagementModule/commit/2eb530e90d6f8796c7141b559d0523d66d8af0d6))

## [1.4.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.3.1...v1.4.0) (2026-07-12)


### Features

* add 13 catalog DbSets and xml doc to ApplicationDbContext ([aeb8986](https://github.com/EdumyVietNam/SystemManagementModule/commit/aeb89860edacbaa0f726c02437171e62283cd43a))
* add xml doc comments, rename navigation/fk properties ([93cf025](https://github.com/EdumyVietNam/SystemManagementModule/commit/93cf025378d07d35455d0d84f7bac27c2598f8d9))
* complete Fluent API configuration for DbContext ([d0c1468](https://github.com/EdumyVietNam/SystemManagementModule/commit/d0c1468144e964a229e511840ec0b2887ef388dd))
* create migration ([1dfa077](https://github.com/EdumyVietNam/SystemManagementModule/commit/1dfa0779f343e06708b703c1e87d7574b146cac8))
* declare models ([cdc2784](https://github.com/EdumyVietNam/SystemManagementModule/commit/cdc27849a94e6c25327095bdba4995c0b326749c))
* rename entities CatalogXxx -&gt; CAT_Xxx ([604234c](https://github.com/EdumyVietNam/SystemManagementModule/commit/604234c8d83b07c3a075aa1505a6e4715a14a861))


### Bug Fixes

* remove AspNet and UserActionToken tables from migration, keep only CAT_* ([623ce64](https://github.com/EdumyVietNam/SystemManagementModule/commit/623ce640b13e6a2cdd06e3b62109e633895a8181))
* rename foreign key ([9513042](https://github.com/EdumyVietNam/SystemManagementModule/commit/9513042f5ed0844e05b82b998af54290dacfc4cc))
* replace old empty migration with fresh InitialCreate ([e034278](https://github.com/EdumyVietNam/SystemManagementModule/commit/e0342784a31fb4593422838bfcbdf1deb588f7df))
* standardize DateTime to UtcNow across the system ([388850e](https://github.com/EdumyVietNam/SystemManagementModule/commit/388850ee2ca1ce07d7e5b90c7b1b748d05c13c39))

## [1.3.1](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.3.0...v1.3.1) (2026-07-08)


### Bug Fixes

* ai ocntext ([7a7533e](https://github.com/EdumyVietNam/SystemManagementModule/commit/7a7533e138a8ae95c8b3d90b814298b62220be81))

## [1.3.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.2.0...v1.3.0) (2026-07-08)


### Features

* **ai-context:** add AI agent configuration files ([d866f4d](https://github.com/EdumyVietNam/SystemManagementModule/commit/d866f4dc7647450601f496244dd4234336c5a773))

## [1.2.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.1.0...v1.2.0) (2026-07-07)


### Features

* them ApplicationDbContext (IdentityDbContext) ([665b835](https://github.com/EdumyVietNam/SystemManagementModule/commit/665b83505ebc9da2496d0270376b8485b7981236))
* them Constants, BaseEntity, Configurations (Jwt, Security, Smtp, GoogleOAuth) ([dd6585d](https://github.com/EdumyVietNam/SystemManagementModule/commit/dd6585db5a38cdebb03e336905f8e64c7bae464c))
* them Entities (ApplicationUser, UserActionToken) ([165379f](https://github.com/EdumyVietNam/SystemManagementModule/commit/165379fde54a172b739230c787e103e45cdd5769))
* them Repository base (IRepository, Repository) va Service base (IEntityServices, EntityServices) ([92553a8](https://github.com/EdumyVietNam/SystemManagementModule/commit/92553a83c71242bf599c63fae41d0bcc05cd5268))


### Bug Fixes

* dong bo csproj (packages, references, versions) ([7af5c5c](https://github.com/EdumyVietNam/SystemManagementModule/commit/7af5c5c60b6072b87a01e0a0d8e4b0342c1fb522))
* dong bo Program.cs, appsettings (JWT, Identity, Autofac, Swagger pipeline) ([7a02e03](https://github.com/EdumyVietNam/SystemManagementModule/commit/7a02e033cacd6372eb091d40113280f8dd022bb6))

## [1.1.0](https://github.com/EdumyVietNam/SystemManagementModule/compare/v1.0.0...v1.1.0) (2026-06-30)


### Features

* configure localization with vi and en support ([7660810](https://github.com/EdumyVietNam/SystemManagementModule/commit/76608104141f8dddb9162ea20454d7eb895a67a8))

## 1.0.0 (2026-06-30)


### Features

* implement Dependency Injection architecture with Autofac modules ([1a53b08](https://github.com/EdumyVietNam/SystemManagementModule/commit/1a53b08628470e52e62c9b6f7dcd46337a4ab0e7))
