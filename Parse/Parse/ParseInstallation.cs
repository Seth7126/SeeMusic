using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Push.Internal;

namespace Parse
{
	// Token: 0x02000038 RID: 56
	public class ParseInstallation : ParseObject
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000B824 File Offset: 0x00009A24
		public unsafe static IParseCurrentInstallationController CurrentInstallationController
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1009596, RefRangeEnd = 1009601, XrefRangeStart = 1009588, XrefRangeEnd = 1009596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_CurrentInstallationController_Internal_Static_get_IParseCurrentInstallationController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentInstallationController>(intPtr3) : null;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B86C File Offset: 0x00009A6C
		public unsafe static IDeviceInfoController DeviceInfoController
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1009609, RefRangeEnd = 1009615, XrefRangeStart = 1009601, XrefRangeEnd = 1009609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_DeviceInfoController_Internal_Static_get_IDeviceInfoController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDeviceInfoController>(intPtr3) : null;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000B8B4 File Offset: 0x00009AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009615, XrefRangeEnd = 1009623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseInstallation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000B900 File Offset: 0x00009B00
		public unsafe static ParseInstallation CurrentInstallation
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1009640, RefRangeEnd = 1009642, XrefRangeStart = 1009623, XrefRangeEnd = 1009640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_CurrentInstallation_Public_Static_get_ParseInstallation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr3) : null;
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000B948 File Offset: 0x00009B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009642, XrefRangeEnd = 1009650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearInMemoryInstallation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_ClearInMemoryInstallation_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000B97C File Offset: 0x00009B7C
		public unsafe static ParseQuery<ParseInstallation> Query
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1009656, RefRangeEnd = 1009657, XrefRangeStart = 1009650, XrefRangeEnd = 1009656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseInstallation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseInstallation>>(intPtr3) : null;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000B9C4 File Offset: 0x00009BC4
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000BA14 File Offset: 0x00009C14
		public unsafe Guid InstallationId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009657, XrefRangeEnd = 1009670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_InstallationId_Public_get_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009670, XrefRangeEnd = 1009676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_InstallationId_Internal_set_Void_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000BA68 File Offset: 0x00009C68
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		public unsafe string DeviceType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009676, XrefRangeEnd = 1009681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_DeviceType_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009681, XrefRangeEnd = 1009686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_DeviceType_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000BB10 File Offset: 0x00009D10
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000BB5C File Offset: 0x00009D5C
		public unsafe string AppName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009686, XrefRangeEnd = 1009691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_AppName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009691, XrefRangeEnd = 1009696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_AppName_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000BBB8 File Offset: 0x00009DB8
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000BC04 File Offset: 0x00009E04
		public unsafe string AppVersion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009696, XrefRangeEnd = 1009701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_AppVersion_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009701, XrefRangeEnd = 1009706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_AppVersion_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000BC60 File Offset: 0x00009E60
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000BCAC File Offset: 0x00009EAC
		public unsafe string AppIdentifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009706, XrefRangeEnd = 1009711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_AppIdentifier_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009711, XrefRangeEnd = 1009716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_AppIdentifier_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000BD08 File Offset: 0x00009F08
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000BD54 File Offset: 0x00009F54
		public unsafe string TimeZone
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009716, XrefRangeEnd = 1009721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_TimeZone_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009721, XrefRangeEnd = 1009726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_TimeZone_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000BDB0 File Offset: 0x00009FB0
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000BDFC File Offset: 0x00009FFC
		public unsafe string LocaleIdentifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009726, XrefRangeEnd = 1009731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_LocaleIdentifier_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009731, XrefRangeEnd = 1009736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_LocaleIdentifier_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000BE58 File Offset: 0x0000A058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009736, XrefRangeEnd = 1009749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLocaleIdentifier()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_GetLocaleIdentifier_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000BEFC File Offset: 0x0000A0FC
		public unsafe Version ParseVersion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009749, XrefRangeEnd = 1009759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_ParseVersion_Public_get_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009759, XrefRangeEnd = 1009765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_ParseVersion_Private_set_Void_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000BF58 File Offset: 0x0000A158
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
		public unsafe IList<string> Channels
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009765, XrefRangeEnd = 1009770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_get_Channels_Public_get_IList_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<string>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009770, XrefRangeEnd = 1009775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_set_Channels_Public_set_Void_IList_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000C00C File Offset: 0x0000A20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009775, XrefRangeEnd = 1009782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsKeyMutable(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseInstallation.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000C080 File Offset: 0x0000A280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009782, XrefRangeEnd = 1009895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task SaveAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseInstallation.NativeMethodInfoPtr_SaveAsync_Protected_Virtual_Task_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000C118 File Offset: 0x0000A318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Version GetParseVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr_GetParseVersion_Private_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000C170 File Offset: 0x0000A370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009895, XrefRangeEnd = 1010619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task __n__0(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.NativeMethodInfoPtr___n__0_Private_Task_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000C1FC File Offset: 0x0000A3FC
		// Note: this type is marked as 'beforefieldinit'.
		static ParseInstallation()
		{
			Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseInstallation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr);
			ParseInstallation.NativeFieldInfoPtr_readOnlyKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, "readOnlyKeys");
			ParseInstallation.NativeFieldInfoPtr_TimeZoneNameMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, "TimeZoneNameMap");
			ParseInstallation.NativeFieldInfoPtr_TimeZoneOffsetMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, "TimeZoneOffsetMap");
			ParseInstallation.NativeMethodInfoPtr_get_CurrentInstallationController_Internal_Static_get_IParseCurrentInstallationController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663525);
			ParseInstallation.NativeMethodInfoPtr_get_DeviceInfoController_Internal_Static_get_IDeviceInfoController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663526);
			ParseInstallation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663527);
			ParseInstallation.NativeMethodInfoPtr_get_CurrentInstallation_Public_Static_get_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663528);
			ParseInstallation.NativeMethodInfoPtr_ClearInMemoryInstallation_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663529);
			ParseInstallation.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663530);
			ParseInstallation.NativeMethodInfoPtr_get_InstallationId_Public_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663531);
			ParseInstallation.NativeMethodInfoPtr_set_InstallationId_Internal_set_Void_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663532);
			ParseInstallation.NativeMethodInfoPtr_get_DeviceType_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663533);
			ParseInstallation.NativeMethodInfoPtr_set_DeviceType_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663534);
			ParseInstallation.NativeMethodInfoPtr_get_AppName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663535);
			ParseInstallation.NativeMethodInfoPtr_set_AppName_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663536);
			ParseInstallation.NativeMethodInfoPtr_get_AppVersion_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663537);
			ParseInstallation.NativeMethodInfoPtr_set_AppVersion_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663538);
			ParseInstallation.NativeMethodInfoPtr_get_AppIdentifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663539);
			ParseInstallation.NativeMethodInfoPtr_set_AppIdentifier_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663540);
			ParseInstallation.NativeMethodInfoPtr_get_TimeZone_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663541);
			ParseInstallation.NativeMethodInfoPtr_set_TimeZone_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663542);
			ParseInstallation.NativeMethodInfoPtr_get_LocaleIdentifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663543);
			ParseInstallation.NativeMethodInfoPtr_set_LocaleIdentifier_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663544);
			ParseInstallation.NativeMethodInfoPtr_GetLocaleIdentifier_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663545);
			ParseInstallation.NativeMethodInfoPtr_get_ParseVersion_Public_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663546);
			ParseInstallation.NativeMethodInfoPtr_set_ParseVersion_Private_set_Void_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663547);
			ParseInstallation.NativeMethodInfoPtr_get_Channels_Public_get_IList_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663548);
			ParseInstallation.NativeMethodInfoPtr_set_Channels_Public_set_Void_IList_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663549);
			ParseInstallation.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663550);
			ParseInstallation.NativeMethodInfoPtr_SaveAsync_Protected_Virtual_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663551);
			ParseInstallation.NativeMethodInfoPtr_GetParseVersion_Private_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663552);
			ParseInstallation.NativeMethodInfoPtr___n__0_Private_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, 100663554);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000C4AC File Offset: 0x0000A6AC
		public ParseInstallation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000C4E3 File Offset: 0x0000A6E3
		public unsafe static HashSet<string> readOnlyKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseInstallation.NativeFieldInfoPtr_readOnlyKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseInstallation.NativeFieldInfoPtr_readOnlyKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000C4F8 File Offset: 0x0000A6F8
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000C523 File Offset: 0x0000A723
		public unsafe static Dictionary<string, string> TimeZoneNameMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseInstallation.NativeFieldInfoPtr_TimeZoneNameMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseInstallation.NativeFieldInfoPtr_TimeZoneNameMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000C538 File Offset: 0x0000A738
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000C563 File Offset: 0x0000A763
		public unsafe static Dictionary<TimeSpan, string> TimeZoneOffsetMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseInstallation.NativeFieldInfoPtr_TimeZoneOffsetMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TimeSpan, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseInstallation.NativeFieldInfoPtr_TimeZoneOffsetMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeFieldInfoPtr_readOnlyKeys;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeFieldInfoPtr_TimeZoneNameMap;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeFieldInfoPtr_TimeZoneOffsetMap;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInstallationController_Internal_Static_get_IParseCurrentInstallationController_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceInfoController_Internal_Static_get_IDeviceInfoController_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInstallation_Public_Static_get_ParseInstallation_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_ClearInMemoryInstallation_Internal_Static_Void_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_get_InstallationId_Public_get_Guid_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_set_InstallationId_Internal_set_Void_Guid_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceType_Public_get_String_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_set_DeviceType_Internal_set_Void_String_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_get_AppName_Public_get_String_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_set_AppName_Internal_set_Void_String_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_get_AppVersion_Public_get_String_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_set_AppVersion_Internal_set_Void_String_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_get_AppIdentifier_Public_get_String_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_set_AppIdentifier_Internal_set_Void_String_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeZone_Public_get_String_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_set_TimeZone_Private_set_Void_String_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_get_LocaleIdentifier_Public_get_String_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_set_LocaleIdentifier_Private_set_Void_String_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_GetLocaleIdentifier_Private_String_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_get_ParseVersion_Public_get_Version_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_set_ParseVersion_Private_set_Void_Version_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_get_Channels_Public_get_IList_1_String_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_set_Channels_Public_set_Void_IList_1_String_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Protected_Virtual_Task_Task_CancellationToken_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_GetParseVersion_Private_Version_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Task_Task_CancellationToken_0;

		// Token: 0x02000039 RID: 57
		[ObfuscatedName("Parse.ParseInstallation/<>c__DisplayClass40_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique : Object
		{
			// Token: 0x060001F3 RID: 499 RVA: 0x0000C578 File Offset: 0x0000A778
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F4 RID: 500 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009566, XrefRangeEnd = 1009568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SaveAsync_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060001F5 RID: 501 RVA: 0x0000C634 File Offset: 0x0000A834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009568, XrefRangeEnd = 1009588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SaveAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x0000C6A4 File Offset: 0x0000A8A4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique()
			{
				Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseInstallation>.NativeClassPtr, "<>c__DisplayClass40_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr);
				ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_field_Public_ParseInstallation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr, "<>4__this");
				ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_toAwait = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr, "toAwait");
				ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr, 100663555);
				ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr, 100663556);
				ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique>.NativeClassPtr, 100663557);
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000C748 File Offset: 0x0000A948
			// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000C77C File Offset: 0x0000A97C
			public unsafe ParseInstallation field_Public_ParseInstallation_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_field_Public_ParseInstallation_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_field_Public_ParseInstallation_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060001FA RID: 506 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
			// (set) Token: 0x060001FB RID: 507 RVA: 0x0000C7D8 File Offset: 0x0000A9D8
			public unsafe Task toAwait
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_toAwait);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_toAwait), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060001FC RID: 508 RVA: 0x0000C800 File Offset: 0x0000AA00
			// (set) Token: 0x060001FD RID: 509 RVA: 0x0000C832 File Offset: 0x0000AA32
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseInstallation.ObjectCompilerGeneratedNPrivateSealedPaTatoCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseInstallation_0;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeFieldInfoPtr_toAwait;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__0_Internal_Task_Task_0;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__1_Internal_Task_Task_0;
		}
	}
}
