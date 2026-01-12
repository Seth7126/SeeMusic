using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x02000024 RID: 36
	public static class ProfilerUnsafeUtility : global::Il2CppSystem.Object
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00003FF0 File Offset: 0x000021F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748574, XrefRangeEnd = 748576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref categoryId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_GetCategoryDescription_Public_Static_ProfilerCategoryDescription_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004044 File Offset: 0x00002244
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 748578, RefRangeEnd = 748599, XrefRangeStart = 748576, XrefRangeEnd = 748578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref categoryId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metadataCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_CreateMarker_Public_Static_IntPtr_String_UInt16_MarkerFlags_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000040D8 File Offset: 0x000022D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748601, RefRangeEnd = 748602, XrefRangeStart = 748599, XrefRangeEnd = 748601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetMarker(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_GetMarker_Internal_Static_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004130 File Offset: 0x00002330
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 748604, RefRangeEnd = 748617, XrefRangeStart = 748602, XrefRangeEnd = 748604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginSample(IntPtr markerPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref markerPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_BeginSample_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004178 File Offset: 0x00002378
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 748619, RefRangeEnd = 748622, XrefRangeStart = 748617, XrefRangeEnd = 748619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndSample(IntPtr markerPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref markerPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_EndSample_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000041C0 File Offset: 0x000023C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748622, XrefRangeEnd = 748631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Utf8ToString(byte* chars, int charsLen)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charsLen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_Utf8ToString_Internal_Static_String_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004228 File Offset: 0x00002428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748631, XrefRangeEnd = 748633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref categoryId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerUnsafeUtility.NativeMethodInfoPtr_GetCategoryDescription_Injected_Private_Static_Void_UInt16_byref_ProfilerCategoryDescription_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004284 File Offset: 0x00002484
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerUnsafeUtility()
		{
			Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling.LowLevel.Unsafe", "ProfilerUnsafeUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_GetCategoryDescription_Public_Static_ProfilerCategoryDescription_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663346);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_CreateMarker_Public_Static_IntPtr_String_UInt16_MarkerFlags_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663347);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_GetMarker_Internal_Static_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663348);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_BeginSample_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663349);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_EndSample_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663350);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_Utf8ToString_Internal_Static_String_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663351);
			ProfilerUnsafeUtility.NativeMethodInfoPtr_GetCategoryDescription_Injected_Private_Static_Void_UInt16_byref_ProfilerCategoryDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerUnsafeUtility>.NativeClassPtr, 100663352);
			ProfilerUnsafeUtility.CreateCategoryDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateCategoryDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCategory");
			ProfilerUnsafeUtility.CreateCategory__UnmanagedDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateCategory__UnmanagedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCategory__Unmanaged");
			ProfilerUnsafeUtility.CreateCategory_UnsafeDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateCategory_UnsafeDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCategory_Unsafe");
			ProfilerUnsafeUtility.GetCategoryByName_UnsafeDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.GetCategoryByName_UnsafeDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::GetCategoryByName_Unsafe");
			ProfilerUnsafeUtility.CreateMarker__UnmanagedDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateMarker__UnmanagedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateMarker__Unmanaged");
			ProfilerUnsafeUtility.CreateMarker_UnsafeDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateMarker_UnsafeDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateMarker_Unsafe");
			ProfilerUnsafeUtility.SetMarkerMetadataDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.SetMarkerMetadataDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::SetMarkerMetadata");
			ProfilerUnsafeUtility.SetMarkerMetadata__UnmanagedDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.SetMarkerMetadata__UnmanagedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::SetMarkerMetadata__Unmanaged");
			ProfilerUnsafeUtility.SetMarkerMetadata_UnsafeDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.SetMarkerMetadata_UnsafeDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::SetMarkerMetadata_Unsafe");
			ProfilerUnsafeUtility.BeginSampleWithMetadataDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.BeginSampleWithMetadataDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::BeginSampleWithMetadata");
			ProfilerUnsafeUtility.SingleSampleWithMetadataDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.SingleSampleWithMetadataDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::SingleSampleWithMetadata");
			ProfilerUnsafeUtility.CreateCounterValueDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateCounterValueDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCounterValue");
			ProfilerUnsafeUtility.CreateCounterValue__UnmanagedDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateCounterValue__UnmanagedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCounterValue__Unmanaged");
			ProfilerUnsafeUtility.CreateCounterValue_UnsafeDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateCounterValue_UnsafeDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateCounterValue_Unsafe");
			ProfilerUnsafeUtility.FlushCounterValueDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.FlushCounterValueDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::FlushCounterValue");
			ProfilerUnsafeUtility.CreateFlowDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.CreateFlowDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::CreateFlow");
			ProfilerUnsafeUtility.FlowEventDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.FlowEventDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::FlowEvent");
			ProfilerUnsafeUtility.Internal_BeginWithObjectDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.Internal_BeginWithObjectDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::Internal_BeginWithObject");
			ProfilerUnsafeUtility.Internal_GetNameDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.Internal_GetNameDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::Internal_GetName");
			ProfilerUnsafeUtility.get_TimestampDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.get_TimestampDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::get_Timestamp");
			ProfilerUnsafeUtility.GetCategoryColor_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.GetCategoryColor_InjectedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::GetCategoryColor_Injected");
			ProfilerUnsafeUtility.get_TimestampToNanosecondsConversionRatio_InjectedDelegateField = IL2CPP.ResolveICall<ProfilerUnsafeUtility.get_TimestampToNanosecondsConversionRatio_InjectedDelegate>("Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility::get_TimestampToNanosecondsConversionRatio_Injected");
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ProfilerUnsafeUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000448A File Offset: 0x0000268A
		public static ushort CreateCategory(string name, ProfilerCategoryColor colorIndex)
		{
			return ProfilerUnsafeUtility.CreateCategoryDelegateField(IL2CPP.ManagedStringToIl2Cpp(name), colorIndex);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000044A3 File Offset: 0x000026A3
		public unsafe static ushort CreateCategory__Unmanaged(byte* name, int nameLen, ProfilerCategoryColor colorIndex)
		{
			return ProfilerUnsafeUtility.CreateCategory__UnmanagedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, colorIndex);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000044C0 File Offset: 0x000026C0
		public unsafe static ushort CreateCategory(char* name, int nameLen, ProfilerCategoryColor colorIndex)
		{
			return ProfilerUnsafeUtility.CreateCategory_Unsafe(name, nameLen, colorIndex);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000044DA File Offset: 0x000026DA
		public unsafe static ushort CreateCategory_Unsafe(char* name, int nameLen, ProfilerCategoryColor colorIndex)
		{
			return ProfilerUnsafeUtility.CreateCategory_UnsafeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, colorIndex);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000044F8 File Offset: 0x000026F8
		public unsafe static ushort GetCategoryByName(char* name, int nameLen)
		{
			return ProfilerUnsafeUtility.GetCategoryByName_Unsafe(name, nameLen);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004511 File Offset: 0x00002711
		public unsafe static ushort GetCategoryByName_Unsafe(char* name, int nameLen)
		{
			return ProfilerUnsafeUtility.GetCategoryByName_UnsafeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(name), nameLen);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000452C File Offset: 0x0000272C
		public static global::UnityEngine.Color32 GetCategoryColor(ProfilerCategoryColor colorIndex)
		{
			global::UnityEngine.Color32 color;
			ProfilerUnsafeUtility.GetCategoryColor_Injected(colorIndex, out color);
			return color;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004542 File Offset: 0x00002742
		public unsafe static IntPtr CreateMarker__Unmanaged(byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount)
		{
			return ProfilerUnsafeUtility.CreateMarker__UnmanagedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, categoryId, flags, metadataCount);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004568 File Offset: 0x00002768
		public unsafe static IntPtr CreateMarker(char* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount)
		{
			return ProfilerUnsafeUtility.CreateMarker_Unsafe(name, nameLen, categoryId, flags, metadataCount);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004585 File Offset: 0x00002785
		public unsafe static IntPtr CreateMarker_Unsafe(char* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount)
		{
			return ProfilerUnsafeUtility.CreateMarker_UnsafeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, categoryId, flags, metadataCount);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000045AA File Offset: 0x000027AA
		public static void SetMarkerMetadata(IntPtr markerPtr, int index, string name, byte type, byte unit)
		{
			ProfilerUnsafeUtility.SetMarkerMetadataDelegateField(markerPtr, index, IL2CPP.ManagedStringToIl2Cpp(name), type, unit);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000045CF File Offset: 0x000027CF
		public unsafe static void SetMarkerMetadata__Unmanaged(IntPtr markerPtr, int index, byte* name, int nameLen, byte type, byte unit)
		{
			ProfilerUnsafeUtility.SetMarkerMetadata__UnmanagedDelegateField(markerPtr, index, IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, type, unit);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000045F8 File Offset: 0x000027F8
		public unsafe static void SetMarkerMetadata(IntPtr markerPtr, int index, char* name, int nameLen, byte type, byte unit)
		{
			ProfilerUnsafeUtility.SetMarkerMetadata_Unsafe(markerPtr, index, name, nameLen, type, unit);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004609 File Offset: 0x00002809
		public unsafe static void SetMarkerMetadata_Unsafe(IntPtr markerPtr, int index, char* name, int nameLen, byte type, byte unit)
		{
			ProfilerUnsafeUtility.SetMarkerMetadata_UnsafeDelegateField(markerPtr, index, IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, type, unit);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004632 File Offset: 0x00002832
		public unsafe static void BeginSampleWithMetadata(IntPtr markerPtr, int metadataCount, void* metadata)
		{
			ProfilerUnsafeUtility.BeginSampleWithMetadataDelegateField(markerPtr, metadataCount, IL2CPP.Il2CppObjectBaseToPtr(metadata));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000464F File Offset: 0x0000284F
		public unsafe static void SingleSampleWithMetadata(IntPtr markerPtr, int metadataCount, void* metadata)
		{
			ProfilerUnsafeUtility.SingleSampleWithMetadataDelegateField(markerPtr, metadataCount, IL2CPP.Il2CppObjectBaseToPtr(metadata));
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000466C File Offset: 0x0000286C
		public unsafe static void* CreateCounterValue(out IntPtr counterPtr, string name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions)
		{
			IntPtr intPtr = ProfilerUnsafeUtility.CreateCounterValueDelegateField(out counterPtr, IL2CPP.ManagedStringToIl2Cpp(name), categoryId, flags, dataType, dataUnit, dataSize, counterOptions);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000046C0 File Offset: 0x000028C0
		public unsafe static void* CreateCounterValue__Unmanaged(out IntPtr counterPtr, byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions)
		{
			IntPtr intPtr = ProfilerUnsafeUtility.CreateCounterValue__UnmanagedDelegateField(out counterPtr, IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, categoryId, flags, dataType, dataUnit, dataSize, counterOptions);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004718 File Offset: 0x00002918
		public unsafe static void* CreateCounterValue(out IntPtr counterPtr, char* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions)
		{
			return ProfilerUnsafeUtility.CreateCounterValue_Unsafe(out counterPtr, name, nameLen, categoryId, flags, dataType, dataUnit, dataSize, counterOptions);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004740 File Offset: 0x00002940
		public unsafe static void* CreateCounterValue_Unsafe(out IntPtr counterPtr, char* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions)
		{
			IntPtr intPtr = ProfilerUnsafeUtility.CreateCounterValue_UnsafeDelegateField(out counterPtr, IL2CPP.Il2CppObjectBaseToPtr(name), nameLen, categoryId, flags, dataType, dataUnit, dataSize, counterOptions);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004798 File Offset: 0x00002998
		public unsafe static void FlushCounterValue(void* counterValuePtr)
		{
			ProfilerUnsafeUtility.FlushCounterValueDelegateField(IL2CPP.Il2CppObjectBaseToPtr(counterValuePtr));
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000047AD File Offset: 0x000029AD
		public static uint CreateFlow(ushort categoryId)
		{
			return ProfilerUnsafeUtility.CreateFlowDelegateField(categoryId);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000047BD File Offset: 0x000029BD
		public static void FlowEvent(uint flowId, ProfilerFlowEventType flowEventType)
		{
			ProfilerUnsafeUtility.FlowEventDelegateField(flowId, flowEventType);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000047D1 File Offset: 0x000029D1
		public static void Internal_BeginWithObject(IntPtr markerPtr, global::UnityEngine.Object contextUnityObject)
		{
			ProfilerUnsafeUtility.Internal_BeginWithObjectDelegateField(markerPtr, IL2CPP.Il2CppObjectBaseToPtr(contextUnityObject));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000047EC File Offset: 0x000029EC
		public static string Internal_GetName(IntPtr markerPtr)
		{
			IntPtr intPtr = ProfilerUnsafeUtility.Internal_GetNameDelegateField(markerPtr);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00004814 File Offset: 0x00002A14
		public static long Timestamp
		{
			get
			{
				return ProfilerUnsafeUtility.get_TimestampDelegateField();
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00004820 File Offset: 0x00002A20
		public static ProfilerUnsafeUtility.TimestampConversionRatio TimestampToNanosecondsConversionRatio
		{
			get
			{
				ProfilerUnsafeUtility.TimestampConversionRatio timestampConversionRatio;
				ProfilerUnsafeUtility.get_TimestampToNanosecondsConversionRatio_Injected(out timestampConversionRatio);
				return timestampConversionRatio;
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004835 File Offset: 0x00002A35
		public static void GetCategoryColor_Injected(ProfilerCategoryColor colorIndex, out global::UnityEngine.Color32 ret)
		{
			ProfilerUnsafeUtility.GetCategoryColor_InjectedDelegateField(colorIndex, out ret);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004849 File Offset: 0x00002A49
		public static void get_TimestampToNanosecondsConversionRatio_Injected(out ProfilerUnsafeUtility.TimestampConversionRatio ret)
		{
			ProfilerUnsafeUtility.get_TimestampToNanosecondsConversionRatio_InjectedDelegateField(out ret);
		}

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_GetCategoryDescription_Public_Static_ProfilerCategoryDescription_UInt16_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_CreateMarker_Public_Static_IntPtr_String_UInt16_MarkerFlags_Int32_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_GetMarker_Internal_Static_IntPtr_String_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_BeginSample_Public_Static_Void_IntPtr_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_EndSample_Public_Static_Void_IntPtr_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_Utf8ToString_Internal_Static_String_ptr_Byte_Int32_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_GetCategoryDescription_Injected_Private_Static_Void_UInt16_byref_ProfilerCategoryDescription_0;

		// Token: 0x040000A5 RID: 165
		private static readonly ProfilerUnsafeUtility.CreateCategoryDelegate CreateCategoryDelegateField;

		// Token: 0x040000A6 RID: 166
		private static readonly ProfilerUnsafeUtility.CreateCategory__UnmanagedDelegate CreateCategory__UnmanagedDelegateField;

		// Token: 0x040000A7 RID: 167
		private static readonly ProfilerUnsafeUtility.CreateCategory_UnsafeDelegate CreateCategory_UnsafeDelegateField;

		// Token: 0x040000A8 RID: 168
		private static readonly ProfilerUnsafeUtility.GetCategoryByName_UnsafeDelegate GetCategoryByName_UnsafeDelegateField;

		// Token: 0x040000A9 RID: 169
		private static readonly ProfilerUnsafeUtility.CreateMarker__UnmanagedDelegate CreateMarker__UnmanagedDelegateField;

		// Token: 0x040000AA RID: 170
		private static readonly ProfilerUnsafeUtility.CreateMarker_UnsafeDelegate CreateMarker_UnsafeDelegateField;

		// Token: 0x040000AB RID: 171
		private static readonly ProfilerUnsafeUtility.SetMarkerMetadataDelegate SetMarkerMetadataDelegateField;

		// Token: 0x040000AC RID: 172
		private static readonly ProfilerUnsafeUtility.SetMarkerMetadata__UnmanagedDelegate SetMarkerMetadata__UnmanagedDelegateField;

		// Token: 0x040000AD RID: 173
		private static readonly ProfilerUnsafeUtility.SetMarkerMetadata_UnsafeDelegate SetMarkerMetadata_UnsafeDelegateField;

		// Token: 0x040000AE RID: 174
		private static readonly ProfilerUnsafeUtility.BeginSampleWithMetadataDelegate BeginSampleWithMetadataDelegateField;

		// Token: 0x040000AF RID: 175
		private static readonly ProfilerUnsafeUtility.SingleSampleWithMetadataDelegate SingleSampleWithMetadataDelegateField;

		// Token: 0x040000B0 RID: 176
		private static readonly ProfilerUnsafeUtility.CreateCounterValueDelegate CreateCounterValueDelegateField;

		// Token: 0x040000B1 RID: 177
		private static readonly ProfilerUnsafeUtility.CreateCounterValue__UnmanagedDelegate CreateCounterValue__UnmanagedDelegateField;

		// Token: 0x040000B2 RID: 178
		private static readonly ProfilerUnsafeUtility.CreateCounterValue_UnsafeDelegate CreateCounterValue_UnsafeDelegateField;

		// Token: 0x040000B3 RID: 179
		private static readonly ProfilerUnsafeUtility.FlushCounterValueDelegate FlushCounterValueDelegateField;

		// Token: 0x040000B4 RID: 180
		private static readonly ProfilerUnsafeUtility.CreateFlowDelegate CreateFlowDelegateField;

		// Token: 0x040000B5 RID: 181
		private static readonly ProfilerUnsafeUtility.FlowEventDelegate FlowEventDelegateField;

		// Token: 0x040000B6 RID: 182
		private static readonly ProfilerUnsafeUtility.Internal_BeginWithObjectDelegate Internal_BeginWithObjectDelegateField;

		// Token: 0x040000B7 RID: 183
		private static readonly ProfilerUnsafeUtility.Internal_GetNameDelegate Internal_GetNameDelegateField;

		// Token: 0x040000B8 RID: 184
		private static readonly ProfilerUnsafeUtility.get_TimestampDelegate get_TimestampDelegateField;

		// Token: 0x040000B9 RID: 185
		private static readonly ProfilerUnsafeUtility.GetCategoryColor_InjectedDelegate GetCategoryColor_InjectedDelegateField;

		// Token: 0x040000BA RID: 186
		private static readonly ProfilerUnsafeUtility.get_TimestampToNanosecondsConversionRatio_InjectedDelegate get_TimestampToNanosecondsConversionRatio_InjectedDelegateField;

		// Token: 0x02000025 RID: 37
		public struct TimestampConversionRatio
		{
		}

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000E4 RID: 228
		private delegate ushort CreateCategoryDelegate(IntPtr name, ProfilerCategoryColor colorIndex);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000E6 RID: 230
		private delegate ushort CreateCategory__UnmanagedDelegate(IntPtr name, int nameLen, ProfilerCategoryColor colorIndex);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000E8 RID: 232
		private delegate ushort CreateCategory_UnsafeDelegate(IntPtr name, int nameLen, ProfilerCategoryColor colorIndex);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000EA RID: 234
		private delegate ushort GetCategoryByName_UnsafeDelegate(IntPtr name, int nameLen);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000EC RID: 236
		private delegate IntPtr CreateMarker__UnmanagedDelegate(IntPtr name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000EE RID: 238
		private delegate IntPtr CreateMarker_UnsafeDelegate(IntPtr name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000F0 RID: 240
		private delegate void SetMarkerMetadataDelegate(IntPtr markerPtr, int index, IntPtr name, byte type, byte unit);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000F2 RID: 242
		private delegate void SetMarkerMetadata__UnmanagedDelegate(IntPtr markerPtr, int index, IntPtr name, int nameLen, byte type, byte unit);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000F4 RID: 244
		private delegate void SetMarkerMetadata_UnsafeDelegate(IntPtr markerPtr, int index, IntPtr name, int nameLen, byte type, byte unit);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000F6 RID: 246
		private delegate void BeginSampleWithMetadataDelegate(IntPtr markerPtr, int metadataCount, IntPtr metadata);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000F8 RID: 248
		private delegate void SingleSampleWithMetadataDelegate(IntPtr markerPtr, int metadataCount, IntPtr metadata);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000FA RID: 250
		private delegate IntPtr CreateCounterValueDelegate([Out] IntPtr counterPtr, IntPtr name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060000FC RID: 252
		private delegate IntPtr CreateCounterValue__UnmanagedDelegate([Out] IntPtr counterPtr, IntPtr name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060000FE RID: 254
		private delegate IntPtr CreateCounterValue_UnsafeDelegate([Out] IntPtr counterPtr, IntPtr name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000100 RID: 256
		private delegate void FlushCounterValueDelegate(IntPtr counterValuePtr);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000102 RID: 258
		private delegate uint CreateFlowDelegate(ushort categoryId);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000104 RID: 260
		private delegate void FlowEventDelegate(uint flowId, ProfilerFlowEventType flowEventType);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate void Internal_BeginWithObjectDelegate(IntPtr markerPtr, IntPtr contextUnityObject);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate IntPtr Internal_GetNameDelegate(IntPtr markerPtr);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600010A RID: 266
		private delegate long get_TimestampDelegate();

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x0600010C RID: 268
		private delegate void GetCategoryColor_InjectedDelegate(ProfilerCategoryColor colorIndex, [Out] IntPtr ret);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate void get_TimestampToNanosecondsConversionRatio_InjectedDelegate([Out] IntPtr ret);
	}
}
