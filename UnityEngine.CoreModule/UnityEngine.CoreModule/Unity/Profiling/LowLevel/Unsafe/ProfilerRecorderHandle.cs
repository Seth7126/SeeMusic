using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x0200001E RID: 30
	[StructLayout(2)]
	public struct ProfilerRecorderHandle
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00003B60 File Offset: 0x00001D60
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilerRecorderHandle(ulong handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderHandle.NativeMethodInfoPtr__ctor_Internal_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003BA8 File Offset: 0x00001DA8
		public unsafe bool Valid
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 748564, RefRangeEnd = 748566, XrefRangeStart = 748564, XrefRangeEnd = 748564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderHandle.NativeMethodInfoPtr_get_Valid_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003BEC File Offset: 0x00001DEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 748568, RefRangeEnd = 748570, XrefRangeStart = 748566, XrefRangeEnd = 748568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProfilerRecorderDescription GetDescription(ProfilerRecorderHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderHandle.NativeMethodInfoPtr_GetDescription_Public_Static_ProfilerRecorderDescription_ProfilerRecorderHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003C40 File Offset: 0x00001E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748570, XrefRangeEnd = 748572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProfilerRecorderDescription GetDescriptionInternal(ProfilerRecorderHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderHandle.NativeMethodInfoPtr_GetDescriptionInternal_Private_Static_ProfilerRecorderDescription_ProfilerRecorderHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003C94 File Offset: 0x00001E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748572, XrefRangeEnd = 748574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDescriptionInternal_Injected(ref ProfilerRecorderHandle handle, out ProfilerRecorderDescription ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderHandle.NativeMethodInfoPtr_GetDescriptionInternal_Injected_Private_Static_Void_byref_ProfilerRecorderHandle_byref_ProfilerRecorderDescription_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003CF0 File Offset: 0x00001EF0
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerRecorderHandle()
		{
			Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling.LowLevel.Unsafe", "ProfilerRecorderHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr);
			ProfilerRecorderHandle.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, "handle");
			ProfilerRecorderHandle.NativeMethodInfoPtr__ctor_Internal_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, 100663341);
			ProfilerRecorderHandle.NativeMethodInfoPtr_get_Valid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, 100663342);
			ProfilerRecorderHandle.NativeMethodInfoPtr_GetDescription_Public_Static_ProfilerRecorderDescription_ProfilerRecorderHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, 100663343);
			ProfilerRecorderHandle.NativeMethodInfoPtr_GetDescriptionInternal_Private_Static_ProfilerRecorderDescription_ProfilerRecorderHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, 100663344);
			ProfilerRecorderHandle.NativeMethodInfoPtr_GetDescriptionInternal_Injected_Private_Static_Void_byref_ProfilerRecorderHandle_byref_ProfilerRecorderDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, 100663345);
			ProfilerRecorderHandle.GetAvailableDelegateField = IL2CPP.ResolveICall<ProfilerRecorderHandle.GetAvailableDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle::GetAvailable");
			ProfilerRecorderHandle.GetByName_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorderHandle.GetByName_InjectedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle::GetByName_Injected");
			ProfilerRecorderHandle.GetByName__Unmanaged_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorderHandle.GetByName__Unmanaged_InjectedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle::GetByName__Unmanaged_Injected");
			ProfilerRecorderHandle.GetByName_Unsafe_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerRecorderHandle.GetByName_Unsafe_InjectedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle::GetByName_Unsafe_Injected");
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003DD4 File Offset: 0x00001FD4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProfilerRecorderHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003DE8 File Offset: 0x00001FE8
		public static ProfilerRecorderHandle Get(ProfilerMarker marker)
		{
			return new ProfilerRecorderHandle((ulong)marker.Handle.ToInt64());
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003E10 File Offset: 0x00002010
		public static ProfilerRecorderHandle Get(ProfilerCategory category, string statName)
		{
			bool flag = string.IsNullOrEmpty(statName);
			if (flag)
			{
				throw new ArgumentException("String must be not null or empty", "statName");
			}
			return ProfilerRecorderHandle.GetByName(category, statName);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003E43 File Offset: 0x00002043
		public static void GetAvailable(List<ProfilerRecorderHandle> outRecorderHandleList)
		{
			ProfilerRecorderHandle.GetAvailableDelegateField(IL2CPP.Il2CppObjectBaseToPtr(outRecorderHandleList));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003E58 File Offset: 0x00002058
		public static ProfilerRecorderHandle GetByName(ProfilerCategory category, string name)
		{
			ProfilerRecorderHandle profilerRecorderHandle;
			ProfilerRecorderHandle.GetByName_Injected(ref category, name, out profilerRecorderHandle);
			return profilerRecorderHandle;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003E70 File Offset: 0x00002070
		public unsafe static ProfilerRecorderHandle GetByName__Unmanaged(ProfilerCategory category, byte* name, int nameLen)
		{
			ProfilerRecorderHandle profilerRecorderHandle;
			ProfilerRecorderHandle.GetByName__Unmanaged_Injected(ref category, name, nameLen, out profilerRecorderHandle);
			return profilerRecorderHandle;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003E8C File Offset: 0x0000208C
		public unsafe static ProfilerRecorderHandle GetByName(ProfilerCategory category, char* name, int nameLen)
		{
			return ProfilerRecorderHandle.GetByName_Unsafe(category, name, nameLen);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003EA8 File Offset: 0x000020A8
		public unsafe static ProfilerRecorderHandle GetByName_Unsafe(ProfilerCategory category, char* name, int nameLen)
		{
			ProfilerRecorderHandle profilerRecorderHandle;
			ProfilerRecorderHandle.GetByName_Unsafe_Injected(ref category, name, nameLen, out profilerRecorderHandle);
			return profilerRecorderHandle;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003EC1 File Offset: 0x000020C1
		public static void GetByName_Injected(ref ProfilerCategory category, string name, out ProfilerRecorderHandle ret)
		{
			ProfilerRecorderHandle.GetByName_InjectedDelegateField(ref category, IL2CPP.ManagedStringToIl2Cpp(name), out ret);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003EDE File Offset: 0x000020DE
		public unsafe static void GetByName__Unmanaged_Injected(ref ProfilerCategory category, byte* name, int nameLen, out ProfilerRecorderHandle ret)
		{
			ProfilerRecorderHandle.GetByName__Unmanaged_InjectedDelegateField(ref category, IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, out ret);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00003EFF File Offset: 0x000020FF
		public unsafe static void GetByName_Unsafe_Injected(ref ProfilerCategory category, char* name, int nameLen, out ProfilerRecorderHandle ret)
		{
			ProfilerRecorderHandle.GetByName_Unsafe_InjectedDelegateField(ref category, IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, out ret);
		}

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_UInt64_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_get_Valid_Public_get_Boolean_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Static_ProfilerRecorderDescription_ProfilerRecorderHandle_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_GetDescriptionInternal_Private_Static_ProfilerRecorderDescription_ProfilerRecorderHandle_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_GetDescriptionInternal_Injected_Private_Static_Void_byref_ProfilerRecorderHandle_byref_ProfilerRecorderDescription_0;

		// Token: 0x0400008C RID: 140
		[FieldOffset(0)]
		public readonly ulong handle;

		// Token: 0x0400008D RID: 141
		public const ulong k_InvalidHandle = 18446744073709551615UL;

		// Token: 0x0400008E RID: 142
		private static readonly ProfilerRecorderHandle.GetAvailableDelegate GetAvailableDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly ProfilerRecorderHandle.GetByName_InjectedDelegate GetByName_InjectedDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly ProfilerRecorderHandle.GetByName__Unmanaged_InjectedDelegate GetByName__Unmanaged_InjectedDelegateField;

		// Token: 0x04000091 RID: 145
		private static readonly ProfilerRecorderHandle.GetByName_Unsafe_InjectedDelegate GetByName_Unsafe_InjectedDelegateField;

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000B3 RID: 179
		private delegate void GetAvailableDelegate(IntPtr outRecorderHandleList);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000B5 RID: 181
		private delegate void GetByName_InjectedDelegate(IntPtr category, IntPtr name, [Out] IntPtr ret);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000B7 RID: 183
		private delegate void GetByName__Unmanaged_InjectedDelegate(IntPtr category, IntPtr name, int nameLen, [Out] IntPtr ret);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000B9 RID: 185
		private delegate void GetByName_Unsafe_InjectedDelegate(IntPtr category, IntPtr name, int nameLen, [Out] IntPtr ret);
	}
}
