using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000182 RID: 386
	[Serializable]
	public sealed class OperatingSystem : Object
	{
		// Token: 0x06001456 RID: 5206 RVA: 0x0007C8F8 File Offset: 0x0007AAF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1256905, RefRangeEnd = 1256906, XrefRangeStart = 1256904, XrefRangeEnd = 1256905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperatingSystem(PlatformID platform, Version version)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(version);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr__ctor_Public_Void_PlatformID_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0007C970 File Offset: 0x0007AB70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1256929, RefRangeEnd = 1256931, XrefRangeStart = 1256906, XrefRangeEnd = 1256929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperatingSystem(PlatformID platform, Version version, string servicePack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(version);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(servicePack);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr__ctor_Internal_Void_PlatformID_Version_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0007CA00 File Offset: 0x0007AC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256931, XrefRangeEnd = 1256937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x0007CA78 File Offset: 0x0007AC78
		public unsafe PlatformID Platform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr_get_Platform_Public_get_PlatformID_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0007CAC8 File Offset: 0x0007ACC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256937, XrefRangeEnd = 1256941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0007CB20 File Offset: 0x0007AD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256941, XrefRangeEnd = 1256942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x0007CB6C File Offset: 0x0007AD6C
		public unsafe string VersionString
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1256978, RefRangeEnd = 1256979, XrefRangeStart = 1256942, XrefRangeEnd = 1256978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperatingSystem.NativeMethodInfoPtr_get_VersionString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0007CBB8 File Offset: 0x0007ADB8
		// Note: this type is marked as 'beforefieldinit'.
		static OperatingSystem()
		{
			Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "OperatingSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr);
			OperatingSystem.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, "_version");
			OperatingSystem.NativeFieldInfoPtr__platform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, "_platform");
			OperatingSystem.NativeFieldInfoPtr__servicePack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, "_servicePack");
			OperatingSystem.NativeFieldInfoPtr__versionString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, "_versionString");
			OperatingSystem.NativeMethodInfoPtr__ctor_Public_Void_PlatformID_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666524);
			OperatingSystem.NativeMethodInfoPtr__ctor_Internal_Void_PlatformID_Version_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666525);
			OperatingSystem.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666526);
			OperatingSystem.NativeMethodInfoPtr_get_Platform_Public_get_PlatformID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666527);
			OperatingSystem.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666528);
			OperatingSystem.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666529);
			OperatingSystem.NativeMethodInfoPtr_get_VersionString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperatingSystem>.NativeClassPtr, 100666530);
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0000215C File Offset: 0x0000035C
		public OperatingSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0007CCC4 File Offset: 0x0007AEC4
		// (set) Token: 0x06001460 RID: 5216 RVA: 0x0007CCF8 File Offset: 0x0007AEF8
		public unsafe Version _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__version);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__version), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0007CD20 File Offset: 0x0007AF20
		// (set) Token: 0x06001462 RID: 5218 RVA: 0x0007CD48 File Offset: 0x0007AF48
		public unsafe PlatformID _platform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__platform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__platform)) = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x0007CD6C File Offset: 0x0007AF6C
		// (set) Token: 0x06001464 RID: 5220 RVA: 0x0007CD95 File Offset: 0x0007AF95
		public unsafe string _servicePack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__servicePack);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__servicePack), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x0007CDBC File Offset: 0x0007AFBC
		// (set) Token: 0x06001466 RID: 5222 RVA: 0x0007CDE5 File Offset: 0x0007AFE5
		public unsafe string _versionString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__versionString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperatingSystem.NativeFieldInfoPtr__versionString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040012EA RID: 4842
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x040012EB RID: 4843
		private static readonly IntPtr NativeFieldInfoPtr__platform;

		// Token: 0x040012EC RID: 4844
		private static readonly IntPtr NativeFieldInfoPtr__servicePack;

		// Token: 0x040012ED RID: 4845
		private static readonly IntPtr NativeFieldInfoPtr__versionString;

		// Token: 0x040012EE RID: 4846
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlatformID_Version_0;

		// Token: 0x040012EF RID: 4847
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlatformID_Version_String_0;

		// Token: 0x040012F0 RID: 4848
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040012F1 RID: 4849
		private static readonly IntPtr NativeMethodInfoPtr_get_Platform_Public_get_PlatformID_0;

		// Token: 0x040012F2 RID: 4850
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x040012F3 RID: 4851
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040012F4 RID: 4852
		private static readonly IntPtr NativeMethodInfoPtr_get_VersionString_Public_get_String_0;
	}
}
