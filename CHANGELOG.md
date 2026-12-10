---
last_commit_released: df6ff0c9bd2faedd5263c29d1e439cfa12527fc9
name: EasyBuild.CommitParser
---

# Changelog

All notable changes to this project will be documented in this file.

This project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

This changelog is generated using [EasyBuild.ShipIt](https://github.com/easybuild-org/EasyBuild.ShipIt).

⚠ Only edit the front matter metadata at the top of this file. All other changes will be overwritten when a new release is created.

## 3.0.1 - 2026-12-10

### 🐞 Bug Fixes

* Depend on Thoth.Json.Core instead of Thoth.Json.Newtonsoft ([016c70f](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/016c70f06b92c6f8df934fe8be66c605056ce008))

<strong><small>[View changes on Github](https://github.com/easybuild-org/EasyBuild.CommitParser/compare/58be601e5c49d31bace4ff8626d001f5d214619b..df6ff0c9bd2faedd5263c29d1e439cfa12527fc9)</small></strong>

## 3.0.0 - 2024-12-02

### 🏗️ Breaking changes

* Add `perf`, `revert` and `build` commit type to be on par with Angular convention (most common one) ([b77b4c5](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/b77b4c54584108ec5d0dd9f77bfe5767dce203c8))

<strong><small>[View changes on Github](https://github.com/easybuild-org/EasyBuild.CommitParser/compare/6684bb1ef7f86e30dfb1e73adf1416791feb955d..58be601e5c49d31bace4ff8626d001f5d214619b)</small></strong>

## 2.2.0

### 🚀 Features

- Skip lines starting with `#` when at the end of the body or footer ([6684bb1](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/6684bb1ef7f86e30dfb1e73adf1416791feb955d))

## 2.1.1

### 🐞 Bug Fixes

- Make the footer parser work when body has trailing new lines ([ca7a733](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/ca7a733951f6c728beb7d177637f187f843d57a5))

## 2.1.0

### 🚀 Features

- Add `DotNet.ReproducibleBuilds` trying to make symbols available for debugging purpose by consumer code ([890cb3b](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/890cb3b73046e4ff38101b05e04d2647a0ee9908))

## 2.0.0

### 🚀 Features

- Make the implementation aligned with Conventional Commits specification ([9c97eb5](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/9c97eb5912fced651f37a1c45bda488e48b047fd))

## 1.2.0

### 🚀 Features

- Add `Body` to `CommitMessage` ([eea6c0a](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/eea6c0a2f69fe8655b6afc26810e86eeff12f49d))
- Improve error message if tag is missing and we have a list of tags in the config file ([98ffdf6](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/98ffdf66afa113be7a7396d1f770061be74de63c))
- Re-add `FsToolkit.ErrorHandling` to make the code easier to read (this also bump minimal version of FSharp.Core) ([1f5b8de](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/1f5b8deb7d10dcab100162c8719b39ce7462cf08))

## 1.1.1

### 🐞 Bug Fixes

- Scope and breaking changes are now detected correctly ([c8f1d18](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/c8f1d18318aa98a2a8a1a55468ef879ff194c65f))

## 1.1.0

### 🚀 Features

- Lower FSharp.Core requirements ([1d17830](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/1d17830b97542540e96489f89544ccc7605bd7c9))

## 1.0.0

### 🚀 Features

- Rework the API to be more like a library instead of an internal package ([4c6d03b](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/4c6d03bb543b408fe3c74673a4ed55989fe177fa))

## 0.1.0

### 🚀 Features

- Initial implementation ([2ae7b98](https://github.com/easybuild-org/EasyBuild.CommitParser/commit/2ae7b988d676b84f3432fe14a4b701d963081128))
