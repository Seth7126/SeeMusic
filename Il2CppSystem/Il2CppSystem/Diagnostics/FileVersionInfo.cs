using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200012A RID: 298
	public sealed class FileVersionInfo : Object
	{
		// Token: 0x0600119C RID: 4508 RVA: 0x0005B734 File Offset: 0x00059934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583601, XrefRangeEnd = 583616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileVersionInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0005B780 File Offset: 0x00059980
		public unsafe string Comments
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_Comments_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x0005B7CC File Offset: 0x000599CC
		public unsafe string CompanyName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_CompanyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x0005B818 File Offset: 0x00059A18
		public unsafe int FileBuildPart
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FileBuildPart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0005B868 File Offset: 0x00059A68
		public unsafe string FileDescription
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FileDescription_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x0005B8B4 File Offset: 0x00059AB4
		public unsafe int FileMajorPart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FileMajorPart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0005B904 File Offset: 0x00059B04
		public unsafe int FileMinorPart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FileMinorPart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x0005B954 File Offset: 0x00059B54
		public unsafe string FileName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x0005B9A0 File Offset: 0x00059BA0
		public unsafe int FilePrivatePart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FilePrivatePart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x0005B9F0 File Offset: 0x00059BF0
		public unsafe string FileVersion
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_FileVersion_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x0005BA3C File Offset: 0x00059C3C
		public unsafe string InternalName
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_InternalName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0005BA88 File Offset: 0x00059C88
		public unsafe bool IsDebug
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_IsDebug_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x0005BAD8 File Offset: 0x00059CD8
		public unsafe bool IsPatched
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_IsPatched_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0005BB28 File Offset: 0x00059D28
		public unsafe bool IsPreRelease
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_IsPreRelease_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x0005BB78 File Offset: 0x00059D78
		public unsafe bool IsPrivateBuild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_IsPrivateBuild_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0005BBC8 File Offset: 0x00059DC8
		public unsafe bool IsSpecialBuild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_IsSpecialBuild_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x0005BC18 File Offset: 0x00059E18
		public unsafe string Language
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_Language_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0005BC64 File Offset: 0x00059E64
		public unsafe string LegalCopyright
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_LegalCopyright_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x0005BCB0 File Offset: 0x00059EB0
		public unsafe string LegalTrademarks
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_LegalTrademarks_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0005BCFC File Offset: 0x00059EFC
		public unsafe string OriginalFilename
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_OriginalFilename_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x0005BD48 File Offset: 0x00059F48
		public unsafe string PrivateBuild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_PrivateBuild_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0005BD94 File Offset: 0x00059F94
		public unsafe int ProductBuildPart
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 325682, RefRangeEnd = 325683, XrefRangeStart = 325682, XrefRangeEnd = 325683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_ProductBuildPart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x0005BDE4 File Offset: 0x00059FE4
		public unsafe int ProductMajorPart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_ProductMajorPart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0005BE34 File Offset: 0x0005A034
		public unsafe int ProductMinorPart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_ProductMinorPart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x0005BE84 File Offset: 0x0005A084
		public unsafe string ProductName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_ProductName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x0005BED0 File Offset: 0x0005A0D0
		public unsafe int ProductPrivatePart
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 512841, RefRangeEnd = 512842, XrefRangeStart = 512841, XrefRangeEnd = 512842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_ProductPrivatePart_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0005BF20 File Offset: 0x0005A120
		public unsafe string ProductVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_ProductVersion_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0005BF6C File Offset: 0x0005A16C
		public unsafe string SpecialBuild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_get_SpecialBuild_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0005BFB8 File Offset: 0x0005A1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583616, XrefRangeEnd = 583617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetVersionInfo_icall(char* fileName, int fileName_length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fileName_length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_GetVersionInfo_icall_Private_Void_ptr_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0005C024 File Offset: 0x0005A224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583617, XrefRangeEnd = 583621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetVersionInfo_internal(string fileName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_GetVersionInfo_internal_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0005C080 File Offset: 0x0005A280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583621, XrefRangeEnd = 583646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileVersionInfo GetVersionInfo(string fileName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_GetVersionInfo_Public_Static_FileVersionInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileVersionInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0005C0E0 File Offset: 0x0005A2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583646, XrefRangeEnd = 583648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendFormat(StringBuilder sb, string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_AppendFormat_Private_Static_Void_StringBuilder_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x0005C170 File Offset: 0x0005A370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583648, XrefRangeEnd = 583794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileVersionInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0005C1BB File Offset: 0x0005A3BB
		public static void AppendFormat(StringBuilder sb, string format, params Object[] args)
		{
			FileVersionInfo.AppendFormat(sb, format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0005C1D4 File Offset: 0x0005A3D4
		// Note: this type is marked as 'beforefieldinit'.
		static FileVersionInfo()
		{
			Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "FileVersionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr);
			FileVersionInfo.NativeFieldInfoPtr_comments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "comments");
			FileVersionInfo.NativeFieldInfoPtr_companyname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "companyname");
			FileVersionInfo.NativeFieldInfoPtr_filedescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "filedescription");
			FileVersionInfo.NativeFieldInfoPtr_filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "filename");
			FileVersionInfo.NativeFieldInfoPtr_fileversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "fileversion");
			FileVersionInfo.NativeFieldInfoPtr_internalname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "internalname");
			FileVersionInfo.NativeFieldInfoPtr_language = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "language");
			FileVersionInfo.NativeFieldInfoPtr_legalcopyright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "legalcopyright");
			FileVersionInfo.NativeFieldInfoPtr_legaltrademarks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "legaltrademarks");
			FileVersionInfo.NativeFieldInfoPtr_originalfilename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "originalfilename");
			FileVersionInfo.NativeFieldInfoPtr_privatebuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "privatebuild");
			FileVersionInfo.NativeFieldInfoPtr_productname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "productname");
			FileVersionInfo.NativeFieldInfoPtr_productversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "productversion");
			FileVersionInfo.NativeFieldInfoPtr_specialbuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "specialbuild");
			FileVersionInfo.NativeFieldInfoPtr_isdebug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "isdebug");
			FileVersionInfo.NativeFieldInfoPtr_ispatched = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "ispatched");
			FileVersionInfo.NativeFieldInfoPtr_isprerelease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "isprerelease");
			FileVersionInfo.NativeFieldInfoPtr_isprivatebuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "isprivatebuild");
			FileVersionInfo.NativeFieldInfoPtr_isspecialbuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "isspecialbuild");
			FileVersionInfo.NativeFieldInfoPtr_filemajorpart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "filemajorpart");
			FileVersionInfo.NativeFieldInfoPtr_fileminorpart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "fileminorpart");
			FileVersionInfo.NativeFieldInfoPtr_filebuildpart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "filebuildpart");
			FileVersionInfo.NativeFieldInfoPtr_fileprivatepart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "fileprivatepart");
			FileVersionInfo.NativeFieldInfoPtr_productmajorpart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "productmajorpart");
			FileVersionInfo.NativeFieldInfoPtr_productminorpart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "productminorpart");
			FileVersionInfo.NativeFieldInfoPtr_productbuildpart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "productbuildpart");
			FileVersionInfo.NativeFieldInfoPtr_productprivatepart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, "productprivatepart");
			FileVersionInfo.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665549);
			FileVersionInfo.NativeMethodInfoPtr_get_Comments_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665550);
			FileVersionInfo.NativeMethodInfoPtr_get_CompanyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665551);
			FileVersionInfo.NativeMethodInfoPtr_get_FileBuildPart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665552);
			FileVersionInfo.NativeMethodInfoPtr_get_FileDescription_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665553);
			FileVersionInfo.NativeMethodInfoPtr_get_FileMajorPart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665554);
			FileVersionInfo.NativeMethodInfoPtr_get_FileMinorPart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665555);
			FileVersionInfo.NativeMethodInfoPtr_get_FileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665556);
			FileVersionInfo.NativeMethodInfoPtr_get_FilePrivatePart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665557);
			FileVersionInfo.NativeMethodInfoPtr_get_FileVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665558);
			FileVersionInfo.NativeMethodInfoPtr_get_InternalName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665559);
			FileVersionInfo.NativeMethodInfoPtr_get_IsDebug_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665560);
			FileVersionInfo.NativeMethodInfoPtr_get_IsPatched_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665561);
			FileVersionInfo.NativeMethodInfoPtr_get_IsPreRelease_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665562);
			FileVersionInfo.NativeMethodInfoPtr_get_IsPrivateBuild_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665563);
			FileVersionInfo.NativeMethodInfoPtr_get_IsSpecialBuild_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665564);
			FileVersionInfo.NativeMethodInfoPtr_get_Language_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665565);
			FileVersionInfo.NativeMethodInfoPtr_get_LegalCopyright_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665566);
			FileVersionInfo.NativeMethodInfoPtr_get_LegalTrademarks_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665567);
			FileVersionInfo.NativeMethodInfoPtr_get_OriginalFilename_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665568);
			FileVersionInfo.NativeMethodInfoPtr_get_PrivateBuild_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665569);
			FileVersionInfo.NativeMethodInfoPtr_get_ProductBuildPart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665570);
			FileVersionInfo.NativeMethodInfoPtr_get_ProductMajorPart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665571);
			FileVersionInfo.NativeMethodInfoPtr_get_ProductMinorPart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665572);
			FileVersionInfo.NativeMethodInfoPtr_get_ProductName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665573);
			FileVersionInfo.NativeMethodInfoPtr_get_ProductPrivatePart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665574);
			FileVersionInfo.NativeMethodInfoPtr_get_ProductVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665575);
			FileVersionInfo.NativeMethodInfoPtr_get_SpecialBuild_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665576);
			FileVersionInfo.NativeMethodInfoPtr_GetVersionInfo_icall_Private_Void_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665577);
			FileVersionInfo.NativeMethodInfoPtr_GetVersionInfo_internal_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665578);
			FileVersionInfo.NativeMethodInfoPtr_GetVersionInfo_Public_Static_FileVersionInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665579);
			FileVersionInfo.NativeMethodInfoPtr_AppendFormat_Private_Static_Void_StringBuilder_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665580);
			FileVersionInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileVersionInfo>.NativeClassPtr, 100665581);
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0000257C File Offset: 0x0000077C
		public FileVersionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x0005C6B4 File Offset: 0x0005A8B4
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x0005C6DD File Offset: 0x0005A8DD
		public unsafe string comments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_comments);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_comments), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0005C704 File Offset: 0x0005A904
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x0005C72D File Offset: 0x0005A92D
		public unsafe string companyname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_companyname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_companyname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0005C754 File Offset: 0x0005A954
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x0005C77D File Offset: 0x0005A97D
		public unsafe string filedescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filedescription);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filedescription), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0005C7A4 File Offset: 0x0005A9A4
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x0005C7CD File Offset: 0x0005A9CD
		public unsafe string filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0005C7F4 File Offset: 0x0005A9F4
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x0005C81D File Offset: 0x0005AA1D
		public unsafe string fileversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_fileversion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_fileversion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0005C844 File Offset: 0x0005AA44
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x0005C86D File Offset: 0x0005AA6D
		public unsafe string internalname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_internalname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_internalname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0005C894 File Offset: 0x0005AA94
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x0005C8BD File Offset: 0x0005AABD
		public unsafe string language
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_language);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_language), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x0005C8E4 File Offset: 0x0005AAE4
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x0005C90D File Offset: 0x0005AB0D
		public unsafe string legalcopyright
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_legalcopyright);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_legalcopyright), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x0005C934 File Offset: 0x0005AB34
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x0005C95D File Offset: 0x0005AB5D
		public unsafe string legaltrademarks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_legaltrademarks);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_legaltrademarks), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x0005C984 File Offset: 0x0005AB84
		// (set) Token: 0x060011D3 RID: 4563 RVA: 0x0005C9AD File Offset: 0x0005ABAD
		public unsafe string originalfilename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_originalfilename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_originalfilename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x0005C9D4 File Offset: 0x0005ABD4
		// (set) Token: 0x060011D5 RID: 4565 RVA: 0x0005C9FD File Offset: 0x0005ABFD
		public unsafe string privatebuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_privatebuild);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_privatebuild), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x060011D6 RID: 4566 RVA: 0x0005CA24 File Offset: 0x0005AC24
		// (set) Token: 0x060011D7 RID: 4567 RVA: 0x0005CA4D File Offset: 0x0005AC4D
		public unsafe string productname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060011D8 RID: 4568 RVA: 0x0005CA74 File Offset: 0x0005AC74
		// (set) Token: 0x060011D9 RID: 4569 RVA: 0x0005CA9D File Offset: 0x0005AC9D
		public unsafe string productversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productversion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productversion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x0005CAC4 File Offset: 0x0005ACC4
		// (set) Token: 0x060011DB RID: 4571 RVA: 0x0005CAED File Offset: 0x0005ACED
		public unsafe string specialbuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_specialbuild);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_specialbuild), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x0005CB14 File Offset: 0x0005AD14
		// (set) Token: 0x060011DD RID: 4573 RVA: 0x0005CB3C File Offset: 0x0005AD3C
		public unsafe bool isdebug
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isdebug);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isdebug)) = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x0005CB60 File Offset: 0x0005AD60
		// (set) Token: 0x060011DF RID: 4575 RVA: 0x0005CB88 File Offset: 0x0005AD88
		public unsafe bool ispatched
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_ispatched);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_ispatched)) = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0005CBAC File Offset: 0x0005ADAC
		// (set) Token: 0x060011E1 RID: 4577 RVA: 0x0005CBD4 File Offset: 0x0005ADD4
		public unsafe bool isprerelease
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isprerelease);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isprerelease)) = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x0005CBF8 File Offset: 0x0005ADF8
		// (set) Token: 0x060011E3 RID: 4579 RVA: 0x0005CC20 File Offset: 0x0005AE20
		public unsafe bool isprivatebuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isprivatebuild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isprivatebuild)) = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0005CC44 File Offset: 0x0005AE44
		// (set) Token: 0x060011E5 RID: 4581 RVA: 0x0005CC6C File Offset: 0x0005AE6C
		public unsafe bool isspecialbuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isspecialbuild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_isspecialbuild)) = value;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x0005CC90 File Offset: 0x0005AE90
		// (set) Token: 0x060011E7 RID: 4583 RVA: 0x0005CCB8 File Offset: 0x0005AEB8
		public unsafe int filemajorpart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filemajorpart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filemajorpart)) = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x0005CCDC File Offset: 0x0005AEDC
		// (set) Token: 0x060011E9 RID: 4585 RVA: 0x0005CD04 File Offset: 0x0005AF04
		public unsafe int fileminorpart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_fileminorpart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_fileminorpart)) = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x0005CD28 File Offset: 0x0005AF28
		// (set) Token: 0x060011EB RID: 4587 RVA: 0x0005CD50 File Offset: 0x0005AF50
		public unsafe int filebuildpart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filebuildpart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_filebuildpart)) = value;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x0005CD74 File Offset: 0x0005AF74
		// (set) Token: 0x060011ED RID: 4589 RVA: 0x0005CD9C File Offset: 0x0005AF9C
		public unsafe int fileprivatepart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_fileprivatepart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_fileprivatepart)) = value;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x0005CDC0 File Offset: 0x0005AFC0
		// (set) Token: 0x060011EF RID: 4591 RVA: 0x0005CDE8 File Offset: 0x0005AFE8
		public unsafe int productmajorpart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productmajorpart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productmajorpart)) = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x0005CE0C File Offset: 0x0005B00C
		// (set) Token: 0x060011F1 RID: 4593 RVA: 0x0005CE34 File Offset: 0x0005B034
		public unsafe int productminorpart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productminorpart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productminorpart)) = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x0005CE58 File Offset: 0x0005B058
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x0005CE80 File Offset: 0x0005B080
		public unsafe int productbuildpart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productbuildpart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productbuildpart)) = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0005CEA4 File Offset: 0x0005B0A4
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x0005CECC File Offset: 0x0005B0CC
		public unsafe int productprivatepart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productprivatepart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileVersionInfo.NativeFieldInfoPtr_productprivatepart)) = value;
			}
		}

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeFieldInfoPtr_comments;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeFieldInfoPtr_companyname;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeFieldInfoPtr_filedescription;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeFieldInfoPtr_filename;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeFieldInfoPtr_fileversion;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeFieldInfoPtr_internalname;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeFieldInfoPtr_language;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeFieldInfoPtr_legalcopyright;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeFieldInfoPtr_legaltrademarks;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeFieldInfoPtr_originalfilename;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeFieldInfoPtr_privatebuild;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeFieldInfoPtr_productname;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeFieldInfoPtr_productversion;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeFieldInfoPtr_specialbuild;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeFieldInfoPtr_isdebug;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeFieldInfoPtr_ispatched;

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeFieldInfoPtr_isprerelease;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeFieldInfoPtr_isprivatebuild;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeFieldInfoPtr_isspecialbuild;

		// Token: 0x04000DDE RID: 3550
		private static readonly IntPtr NativeFieldInfoPtr_filemajorpart;

		// Token: 0x04000DDF RID: 3551
		private static readonly IntPtr NativeFieldInfoPtr_fileminorpart;

		// Token: 0x04000DE0 RID: 3552
		private static readonly IntPtr NativeFieldInfoPtr_filebuildpart;

		// Token: 0x04000DE1 RID: 3553
		private static readonly IntPtr NativeFieldInfoPtr_fileprivatepart;

		// Token: 0x04000DE2 RID: 3554
		private static readonly IntPtr NativeFieldInfoPtr_productmajorpart;

		// Token: 0x04000DE3 RID: 3555
		private static readonly IntPtr NativeFieldInfoPtr_productminorpart;

		// Token: 0x04000DE4 RID: 3556
		private static readonly IntPtr NativeFieldInfoPtr_productbuildpart;

		// Token: 0x04000DE5 RID: 3557
		private static readonly IntPtr NativeFieldInfoPtr_productprivatepart;

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeMethodInfoPtr_get_Comments_Public_get_String_0;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeMethodInfoPtr_get_CompanyName_Public_get_String_0;

		// Token: 0x04000DE9 RID: 3561
		private static readonly IntPtr NativeMethodInfoPtr_get_FileBuildPart_Public_get_Int32_0;

		// Token: 0x04000DEA RID: 3562
		private static readonly IntPtr NativeMethodInfoPtr_get_FileDescription_Public_get_String_0;

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_get_FileMajorPart_Public_get_Int32_0;

		// Token: 0x04000DEC RID: 3564
		private static readonly IntPtr NativeMethodInfoPtr_get_FileMinorPart_Public_get_Int32_0;

		// Token: 0x04000DED RID: 3565
		private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_String_0;

		// Token: 0x04000DEE RID: 3566
		private static readonly IntPtr NativeMethodInfoPtr_get_FilePrivatePart_Public_get_Int32_0;

		// Token: 0x04000DEF RID: 3567
		private static readonly IntPtr NativeMethodInfoPtr_get_FileVersion_Public_get_String_0;

		// Token: 0x04000DF0 RID: 3568
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalName_Public_get_String_0;

		// Token: 0x04000DF1 RID: 3569
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDebug_Public_get_Boolean_0;

		// Token: 0x04000DF2 RID: 3570
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPatched_Public_get_Boolean_0;

		// Token: 0x04000DF3 RID: 3571
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPreRelease_Public_get_Boolean_0;

		// Token: 0x04000DF4 RID: 3572
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPrivateBuild_Public_get_Boolean_0;

		// Token: 0x04000DF5 RID: 3573
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSpecialBuild_Public_get_Boolean_0;

		// Token: 0x04000DF6 RID: 3574
		private static readonly IntPtr NativeMethodInfoPtr_get_Language_Public_get_String_0;

		// Token: 0x04000DF7 RID: 3575
		private static readonly IntPtr NativeMethodInfoPtr_get_LegalCopyright_Public_get_String_0;

		// Token: 0x04000DF8 RID: 3576
		private static readonly IntPtr NativeMethodInfoPtr_get_LegalTrademarks_Public_get_String_0;

		// Token: 0x04000DF9 RID: 3577
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalFilename_Public_get_String_0;

		// Token: 0x04000DFA RID: 3578
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateBuild_Public_get_String_0;

		// Token: 0x04000DFB RID: 3579
		private static readonly IntPtr NativeMethodInfoPtr_get_ProductBuildPart_Public_get_Int32_0;

		// Token: 0x04000DFC RID: 3580
		private static readonly IntPtr NativeMethodInfoPtr_get_ProductMajorPart_Public_get_Int32_0;

		// Token: 0x04000DFD RID: 3581
		private static readonly IntPtr NativeMethodInfoPtr_get_ProductMinorPart_Public_get_Int32_0;

		// Token: 0x04000DFE RID: 3582
		private static readonly IntPtr NativeMethodInfoPtr_get_ProductName_Public_get_String_0;

		// Token: 0x04000DFF RID: 3583
		private static readonly IntPtr NativeMethodInfoPtr_get_ProductPrivatePart_Public_get_Int32_0;

		// Token: 0x04000E00 RID: 3584
		private static readonly IntPtr NativeMethodInfoPtr_get_ProductVersion_Public_get_String_0;

		// Token: 0x04000E01 RID: 3585
		private static readonly IntPtr NativeMethodInfoPtr_get_SpecialBuild_Public_get_String_0;

		// Token: 0x04000E02 RID: 3586
		private static readonly IntPtr NativeMethodInfoPtr_GetVersionInfo_icall_Private_Void_ptr_Char_Int32_0;

		// Token: 0x04000E03 RID: 3587
		private static readonly IntPtr NativeMethodInfoPtr_GetVersionInfo_internal_Private_Void_String_0;

		// Token: 0x04000E04 RID: 3588
		private static readonly IntPtr NativeMethodInfoPtr_GetVersionInfo_Public_Static_FileVersionInfo_String_0;

		// Token: 0x04000E05 RID: 3589
		private static readonly IntPtr NativeMethodInfoPtr_AppendFormat_Private_Static_Void_StringBuilder_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000E06 RID: 3590
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
