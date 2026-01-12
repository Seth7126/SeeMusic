using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace ForieroEngine.Extensions
{
	// Token: 0x020000BA RID: 186
	public static class ForieroEngineExtensions : global::Il2CppSystem.Object
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x0001B180 File Offset: 0x00019380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117092, XrefRangeEnd = 1117094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<sbyte> ToSByte(this Il2CppStructArray<byte> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToSByte_Public_Static_Il2CppStructArray_1_SByte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<sbyte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001B1E0 File Offset: 0x000193E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117094, XrefRangeEnd = 1117096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ToByte(this Il2CppStructArray<sbyte> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToByte_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001B240 File Offset: 0x00019440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117096, XrefRangeEnd = 1117112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Il2CppStructArray<byte>> Split(this Il2CppStructArray<byte> bytes, int blockLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blockLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Split_Public_Static_List_1_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Il2CppStructArray<byte>>>(intPtr3) : null;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001B2B4 File Offset: 0x000194B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117113, RefRangeEnd = 1117114, XrefRangeStart = 1117112, XrefRangeEnd = 1117113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Populate<T>(this Il2CppArrayBase<T> array, T defaultVaue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultVaue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultVaue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001B360 File Offset: 0x00019560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117114, XrefRangeEnd = 1117116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> PopulateNullValues<T>(this Il2CppArrayBase<T> array, T defaultVaue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultVaue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultVaue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001B40C File Offset: 0x0001960C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117116, XrefRangeEnd = 1117119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Populate<T>(this Il2CppArrayBase<T> array, int count, T defaultVaue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultVaue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultVaue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001B4C8 File Offset: 0x000196C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117119, XrefRangeEnd = 1117122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> PopulateNullValues<T>(this Il2CppArrayBase<T> array, int count, T defaultVaue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultVaue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultVaue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001B584 File Offset: 0x00019784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117122, XrefRangeEnd = 1117128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> AddLast<T>(this Il2CppArrayBase<T> array, T aNewItem)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = aNewItem;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref aNewItem;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_AddLast_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001B630 File Offset: 0x00019830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117128, XrefRangeEnd = 1117134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> AddFirst<T>(this Il2CppArrayBase<T> array, T aNewItem)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = aNewItem;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref aNewItem;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_AddFirst_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001B6DC File Offset: 0x000198DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117134, XrefRangeEnd = 1117139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log<T>(this Il2CppArrayBase<T> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Log_Public_Static_Void_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001B728 File Offset: 0x00019928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117139, XrefRangeEnd = 1117144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogWarning<T>(this Il2CppArrayBase<T> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_LogWarning_Public_Static_Void_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001B774 File Offset: 0x00019974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117144, XrefRangeEnd = 1117149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogError<T>(this Il2CppArrayBase<T> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_LogError_Public_Static_Void_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001B7C0 File Offset: 0x000199C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117149, XrefRangeEnd = 1117152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Slice<T>(this Il2CppArrayBase<T> source, int index, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Slice_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001B83C File Offset: 0x00019A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117152, XrefRangeEnd = 1117153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Random<T>(this Il2CppArrayBase<T> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Random_Public_Static_T_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001B894 File Offset: 0x00019A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117153, XrefRangeEnd = 1117159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator PlayOneShotDelayed(this AudioSource anAudioSource, AudioClip anAudioClip, float aDelay)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anAudioSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anAudioClip);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDelay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_PlayOneShotDelayed_Public_Static_IEnumerator_AudioSource_AudioClip_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001B920 File Offset: 0x00019B20
		[CallerCount(0)]
		public unsafe static AudioType PlatformAudioType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_PlatformAudioType_Public_Static_AudioType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001B964 File Offset: 0x00019B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117159, XrefRangeEnd = 1117161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PlatformAudioExtension()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_PlatformAudioExtension_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117161, XrefRangeEnd = 1117163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PlatformRuntimeAudioExtension()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_PlatformRuntimeAudioExtension_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001B9DC File Offset: 0x00019BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117163, XrefRangeEnd = 1117165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PlatformFileProtocol()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_PlatformFileProtocol_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001BA18 File Offset: 0x00019C18
		[CallerCount(0)]
		public unsafe static float ToDecibel(this float linear)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref linear;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToDecibel_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001BA6C File Offset: 0x00019C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117165, XrefRangeEnd = 1117166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToLinear(this float dB)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dB;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToLinear_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001BAC0 File Offset: 0x00019CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117166, XrefRangeEnd = 1117206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ToBuffer(this AudioClip ac)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ac);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToBuffer_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001BB20 File Offset: 0x00019D20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117206, XrefRangeEnd = 1117217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 Pixel2Units2D(this Camera c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Pixel2Units2D_Public_Static_Vector2_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001BB78 File Offset: 0x00019D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117217, XrefRangeEnd = 1117227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 Unit2Pixels2D(this Camera c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Unit2Pixels2D_Public_Static_Vector2_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001BBD0 File Offset: 0x00019DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117227, XrefRangeEnd = 1117231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ToWorldSize(this Camera camera, Bounds bounds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToWorldSize_Public_Static_Vector2_Camera_Bounds_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001BC3C File Offset: 0x00019E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117231, XrefRangeEnd = 1117237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ToScreenSize(this Camera camera, Bounds bounds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToScreenSize_Public_Static_Vector2_Camera_Bounds_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001BCA8 File Offset: 0x00019EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117237, XrefRangeEnd = 1117249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect ToScreenRect(this Camera camera, Renderer renderer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToScreenRect_Public_Static_Rect_Camera_Renderer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001BD18 File Offset: 0x00019F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117249, XrefRangeEnd = 1117259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect ToWorldRect(this Camera camera, Renderer renderer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToWorldRect_Public_Static_Rect_Camera_Renderer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001BD88 File Offset: 0x00019F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117259, XrefRangeEnd = 1117264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 EdgePosition(this Camera camera, TextAnchor point, float distance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_EdgePosition_Public_Static_Vector3_Camera_TextAnchor_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001BE08 File Offset: 0x0001A008
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117266, RefRangeEnd = 1117267, XrefRangeStart = 1117264, XrefRangeEnd = 1117266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IndexInRange<T>(this IList<T> list, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_IndexInRange_Public_Static_Boolean_IList_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001BE74 File Offset: 0x0001A074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117267, XrefRangeEnd = 1117299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TValue> Shuffle<TKey, TValue>(this Dictionary<TKey, TValue> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Shuffle_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TValue>>(intPtr3) : null;
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001BED4 File Offset: 0x0001A0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117299, XrefRangeEnd = 1117333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TValue> SortByValue<TKey, TValue>(this Dictionary<TKey, TValue> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_SortByValue_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TValue>>(intPtr3) : null;
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001BF34 File Offset: 0x0001A134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117333, XrefRangeEnd = 1117367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TValue> SortByKey<TKey, TValue>(this Dictionary<TKey, TValue> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_SortByKey_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TValue>>(intPtr3) : null;
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001BF94 File Offset: 0x0001A194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117367, XrefRangeEnd = 1117381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Shuffle<T>(this IList<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_Shuffle_Public_Static_Void_IList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		[CallerCount(0)]
		public unsafe static T PeekOrDefault<T>(this Queue<T> q)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(q);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_PeekOrDefault_Public_Static_T_Queue_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001C038 File Offset: 0x0001A238
		[CallerCount(0)]
		public unsafe static Color R(this Color color, float r)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_R_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001C0A0 File Offset: 0x0001A2A0
		[CallerCount(0)]
		public unsafe static Color G(this Color color, float g)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref g;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_G_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001C108 File Offset: 0x0001A308
		[CallerCount(0)]
		public unsafe static Color B(this Color color, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_B_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001C170 File Offset: 0x0001A370
		[CallerCount(0)]
		public unsafe static Color A(this Color color, float a)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_A_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117381, XrefRangeEnd = 1117388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char IntToHex(this int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_IntToHex_Public_Static_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001C22C File Offset: 0x0001A42C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1117398, RefRangeEnd = 1117406, XrefRangeStart = 1117388, XrefRangeEnd = 1117398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int HexToInt(this char hexChar)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hexChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_HexToInt_Public_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001C280 File Offset: 0x0001A480
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117417, RefRangeEnd = 1117418, XrefRangeStart = 1117406, XrefRangeEnd = 1117417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToHex(this Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToHex_Public_Static_String_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001C2D0 File Offset: 0x0001A4D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117418, XrefRangeEnd = 1117452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color HexToColor(this string hexChars, bool x = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hexChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_HexToColor_Public_Static_Color_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001C33C File Offset: 0x0001A53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117452, XrefRangeEnd = 1117463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToHex(this Color32 color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToHex_Public_Static_String_Color32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001C38C File Offset: 0x0001A58C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117463, XrefRangeEnd = 1117471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color ToColor(this string hex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToColor_Public_Static_Color_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001C3E4 File Offset: 0x0001A5E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117471, XrefRangeEnd = 1117479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 ToColor32(this string hex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToColor32_Public_Static_Color32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001C43C File Offset: 0x0001A63C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117479, XrefRangeEnd = 1117483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color Saturation(this Color color, float saturation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saturation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Saturation_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001C4A4 File Offset: 0x0001A6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117483, XrefRangeEnd = 1117486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Saturation(this Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Saturation_Public_Static_Single_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001C4F8 File Offset: 0x0001A6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117486, XrefRangeEnd = 1117490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color Brightness(this Color color, float brightness)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref brightness;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Brightness_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001C560 File Offset: 0x0001A760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117490, XrefRangeEnd = 1117493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Brightness(this Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Brightness_Public_Static_Single_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001C5B4 File Offset: 0x0001A7B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117493, XrefRangeEnd = 1117497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color Hue(this Color color, float hue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Hue_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001C61C File Offset: 0x0001A81C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117497, XrefRangeEnd = 1117500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Hue(this Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Hue_Public_Static_Single_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001C670 File Offset: 0x0001A870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117500, XrefRangeEnd = 1117504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color Alfa(this Color color, float alfa)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alfa;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Alfa_Public_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001C6D8 File Offset: 0x0001A8D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 887537, RefRangeEnd = 887540, XrefRangeStart = 887537, XrefRangeEnd = 887540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEnum(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_IsEnum_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001C730 File Offset: 0x0001A930
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 887557, RefRangeEnd = 887563, XrefRangeStart = 887557, XrefRangeEnd = 887563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValueType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_IsValueType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001C788 File Offset: 0x0001A988
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1117505, RefRangeEnd = 1117511, XrefRangeStart = 1117504, XrefRangeEnd = 1117505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAssignableFrom(this Type first, Type second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_IsAssignableFrom_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001C7F8 File Offset: 0x0001A9F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1117523, RefRangeEnd = 1117525, XrefRangeStart = 1117511, XrefRangeEnd = 1117523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ForieroEngineExtensions.FireCoroutine FireAction(this MonoBehaviour m, float delay, Action onFire)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFire);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FireAction_Public_Static_FireCoroutine_MonoBehaviour_Single_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.FireCoroutine>(intPtr3) : null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001C884 File Offset: 0x0001AA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117525, XrefRangeEnd = 1117537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ForieroEngineExtensions.FireCoroutine FireAction(this MonoBehaviour m, int frameDelay, Action onFire)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameDelay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFire);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FireAction_Public_Static_FireCoroutine_MonoBehaviour_Int32_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.FireCoroutine>(intPtr3) : null;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001C910 File Offset: 0x0001AB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117537, XrefRangeEnd = 1117589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToStringCached<T>(this T e) where T : Enum
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = e;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref e;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_ToStringCached_Public_Static_String_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117589, XrefRangeEnd = 1117593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt(this Enum enumValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(enumValue));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Enum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001CA04 File Offset: 0x0001AC04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117593, XrefRangeEnd = 1117601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static I GetInterfaceComponent<I>(this GameObject o) where I : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_GetInterfaceComponent_Public_Static_I_GameObject_0<I>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<I>(intPtr, false, true);
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001CA5C File Offset: 0x0001AC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117601, XrefRangeEnd = 1117619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<I> FindObjectsOfInterface<I>(this GameObject o) where I : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_FindObjectsOfInterface_Public_Static_List_1_I_GameObject_0<I>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<I>>(intPtr3) : null;
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0001CABC File Offset: 0x0001ACBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117623, RefRangeEnd = 1117624, XrefRangeStart = 1117619, XrefRangeEnd = 1117623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T AddOrGetComponent<T>(this GameObject o) where T : Component
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_AddOrGetComponent_Public_Static_T_GameObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001CB14 File Offset: 0x0001AD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117624, XrefRangeEnd = 1117635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetComponentUltimate<T>(this GameObject o) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_GetComponentUltimate_Public_Static_T_GameObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117635, XrefRangeEnd = 1117648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> GetComponentsUltimate<T>(this GameObject o) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_GetComponentsUltimate_Public_Static_Il2CppArrayBase_1_T_GameObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001CBC0 File Offset: 0x0001ADC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117648, XrefRangeEnd = 1117665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetSafeComponent<T>(this GameObject obj) where T : MonoBehaviour
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_GetSafeComponent_Public_Static_T_GameObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001CC18 File Offset: 0x0001AE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117702, RefRangeEnd = 1117703, XrefRangeStart = 1117665, XrefRangeEnd = 1117702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderer(this GameObject o, bool enabled, bool recursively = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursively;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetRenderer_Public_Static_Void_GameObject_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001CC88 File Offset: 0x0001AE88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117740, RefRangeEnd = 1117741, XrefRangeStart = 1117703, XrefRangeEnd = 1117740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCollider(this GameObject o, bool enabled, bool recursively = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursively;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetCollider_Public_Static_Void_GameObject_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001CCF8 File Offset: 0x0001AEF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117769, RefRangeEnd = 1117770, XrefRangeStart = 1117741, XrefRangeEnd = 1117769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ChangeLayersRecursively(this GameObject gameObject, int layer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001CD58 File Offset: 0x0001AF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117770, XrefRangeEnd = 1117798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject Add(this GameObject parent, GameObject gameObject, bool reset = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Add_Public_Static_GameObject_GameObject_GameObject_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001CDE4 File Offset: 0x0001AFE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117798, XrefRangeEnd = 1117801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> TakeOrDefault<T>(this IEnumerable<T> enumerable, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_TakeOrDefault_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001CE58 File Offset: 0x0001B058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117801, XrefRangeEnd = 1117820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T RandomOrDefault<T>(this IEnumerable<T> source, Func<T, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_RandomOrDefault_Public_Static_T_IEnumerable_1_T_Func_2_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001CEC8 File Offset: 0x0001B0C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117820, XrefRangeEnd = 1117835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T RandomOrDefault<T>(this IEnumerable<T> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_RandomOrDefault_Public_Static_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001CF20 File Offset: 0x0001B120
		[CallerCount(0)]
		public unsafe static int GreatestCommonDivider(this int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GreatestCommonDivider_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0001CF88 File Offset: 0x0001B188
		[CallerCount(0)]
		public unsafe static float Radians(this float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Radians_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001CFDC File Offset: 0x0001B1DC
		[CallerCount(0)]
		public unsafe static float Degrees(this float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Degrees_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001D030 File Offset: 0x0001B230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117835, XrefRangeEnd = 1117836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Cos(this float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Cos_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001D084 File Offset: 0x0001B284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117836, XrefRangeEnd = 1117837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Sin(this float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Sin_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117837, XrefRangeEnd = 1117838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Tan(this float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Tan_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001D12C File Offset: 0x0001B32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117838, XrefRangeEnd = 1117865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CloneBinaryFormater<T>(this T source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = source;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref source;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_CloneBinaryFormater_Public_Static_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001D1C0 File Offset: 0x0001B3C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117865, XrefRangeEnd = 1117866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CloneNewtonsoftJson<T>(this T source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = source;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref source;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_CloneNewtonsoftJson_Public_Static_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001D254 File Offset: 0x0001B454
		[CallerCount(0)]
		public unsafe static T CloneUnityJson<T>(this T source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = source;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref source;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.MethodInfoStoreGeneric_CloneUnityJson_Public_Static_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117866, XrefRangeEnd = 1117867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isLinux()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_isLinux_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001D32C File Offset: 0x0001B52C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1117884, RefRangeEnd = 1117885, XrefRangeStart = 1117867, XrefRangeEnd = 1117884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FixOSPath(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FixOSPath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001D380 File Offset: 0x0001B580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117885, XrefRangeEnd = 1117895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FixAssetsPath(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FixAssetsPath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001D3D4 File Offset: 0x0001B5D4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1117920, RefRangeEnd = 1117926, XrefRangeStart = 1117895, XrefRangeEnd = 1117920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PrependPersistentPath(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_PrependPersistentPath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001D428 File Offset: 0x0001B628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117926, XrefRangeEnd = 1117927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Distance(this float f1, float f2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref f1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Distance_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001D490 File Offset: 0x0001B690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117927, XrefRangeEnd = 1117928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt(this float f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref f;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001D4E4 File Offset: 0x0001B6E4
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1117928, RefRangeEnd = 1117945, XrefRangeStart = 1117928, XrefRangeEnd = 1117928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt(this bool b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001D538 File Offset: 0x0001B738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117945, XrefRangeEnd = 1117946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Distance(this int i1, int i2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Distance_Public_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001D5A0 File Offset: 0x0001B7A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1117946, RefRangeEnd = 1117950, XrefRangeStart = 1117946, XrefRangeEnd = 1117946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBool(this int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToBool_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117950, XrefRangeEnd = 1117959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect Add(this Rect aRectA, Rect aRectB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aRectA;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aRectB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Add_Public_Static_Rect_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001D65C File Offset: 0x0001B85C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117959, XrefRangeEnd = 1117992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToStringCSV(this Rect rct)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rct;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToStringCSV_Public_Static_String_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001D6AC File Offset: 0x0001B8AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117992, XrefRangeEnd = 1117993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect ParseCSV(this Rect vct, string aStringRect, Rect aDefaultRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vct;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(aStringRect);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDefaultRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ParseCSV_Public_Static_Rect_Rect_String_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001D72C File Offset: 0x0001B92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117993, XrefRangeEnd = 1118011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect StayInAppWindow(this Rect rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_StayInAppWindow_Public_Static_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001D780 File Offset: 0x0001B980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118011, XrefRangeEnd = 1118024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Canvas GetCanvas(this RectTransform rt, bool root = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref root;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetCanvas_Public_Static_Canvas_RectTransform_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr3) : null;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118024, XrefRangeEnd = 1118028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Reset(this RectTransform t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Reset_Public_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001D840 File Offset: 0x0001BA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118028, XrefRangeEnd = 1118029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDefaultScale(this RectTransform trans)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetDefaultScale_Public_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001D88C File Offset: 0x0001BA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118029, XrefRangeEnd = 1118033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPivotAndAnchors(this RectTransform trans, Vector2 aVec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetPivotAndAnchors_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001D8EC File Offset: 0x0001BAEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118033, XrefRangeEnd = 1118036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetAnchors(this RectTransform trans, Vector2 aVec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetAnchors_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001D94C File Offset: 0x0001BB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118036, XrefRangeEnd = 1118038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetSize(this RectTransform trans)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetSize_Public_Static_Vector2_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118038, XrefRangeEnd = 1118040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetWidth(this RectTransform trans)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetWidth_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001D9FC File Offset: 0x0001BBFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118040, XrefRangeEnd = 1118042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetHeight(this RectTransform trans)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetHeight_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001DA54 File Offset: 0x0001BC54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118042, XrefRangeEnd = 1118044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPositionOfPivot(this RectTransform trans, Vector2 newPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetPositionOfPivot_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118044, XrefRangeEnd = 1118052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLeftBottomPosition(this RectTransform trans, Vector2 newPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetLeftBottomPosition_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001DB14 File Offset: 0x0001BD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118052, XrefRangeEnd = 1118060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLeftTopPosition(this RectTransform trans, Vector2 newPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetLeftTopPosition_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001DB74 File Offset: 0x0001BD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118060, XrefRangeEnd = 1118068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRightBottomPosition(this RectTransform trans, Vector2 newPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetRightBottomPosition_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001DBD4 File Offset: 0x0001BDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118068, XrefRangeEnd = 1118076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRightTopPosition(this RectTransform trans, Vector2 newPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetRightTopPosition_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001DC34 File Offset: 0x0001BE34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1118086, RefRangeEnd = 1118089, XrefRangeStart = 1118076, XrefRangeEnd = 1118086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSize(this RectTransform trans, Vector2 newSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetSize_Public_Static_Void_RectTransform_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001DC94 File Offset: 0x0001BE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118089, XrefRangeEnd = 1118095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetWidth(this RectTransform trans, float newSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetWidth_Public_Static_Void_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001DCF4 File Offset: 0x0001BEF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118095, XrefRangeEnd = 1118101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetHeight(this RectTransform trans, float newSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trans);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetHeight_Public_Static_Void_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001DD54 File Offset: 0x0001BF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118101, XrefRangeEnd = 1118106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetScreenCoordinatesOfCorners(RectTransform rt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetScreenCoordinatesOfCorners_Public_Static_Rect_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118106, XrefRangeEnd = 1118116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetPixelPositionOfRect(RectTransform rt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetPixelPositionOfRect_Public_Static_Vector2_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001DE04 File Offset: 0x0001C004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118116, XrefRangeEnd = 1118157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeToScreen(this SpriteRenderer spriteRenderer, ScreenStretch screenStretch, Vector2 scaler, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteRenderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenStretch;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaler;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ResizeToScreen_Public_Static_Void_SpriteRenderer_ScreenStretch_Vector2_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001DE8C File Offset: 0x0001C08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118157, XrefRangeEnd = 1118179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnifyApostrophes(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_UnifyApostrophes_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001DEE0 File Offset: 0x0001C0E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118179, XrefRangeEnd = 1118189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnifyCarriageReturnCR(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_UnifyCarriageReturnCR_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001DF34 File Offset: 0x0001C134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118189, XrefRangeEnd = 1118199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnifyLineFeedLF(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_UnifyLineFeedLF_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001DF88 File Offset: 0x0001C188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118199, XrefRangeEnd = 1118217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnifyCarriageReturnCRLineFeedLF(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_UnifyCarriageReturnCRLineFeedLF_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001DFDC File Offset: 0x0001C1DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118217, XrefRangeEnd = 1118227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char UnifyApostrophe(this char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_UnifyApostrophe_Public_Static_Char_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001E030 File Offset: 0x0001C230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118227, XrefRangeEnd = 1118228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetLast(this string source, int tail_length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tail_length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetLast_Public_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001E098 File Offset: 0x0001C298
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 887137, RefRangeEnd = 887165, XrefRangeStart = 887137, XrefRangeEnd = 887165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullOrEmpty(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118228, XrefRangeEnd = 1118268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DumpCharType(this char aChar)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_DumpCharType_Public_Static_String_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001E140 File Offset: 0x0001C340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118268, XrefRangeEnd = 1118274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncodeTo64(this string toEncode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(toEncode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_EncodeTo64_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001E194 File Offset: 0x0001C394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118274, XrefRangeEnd = 1118280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DecodeFrom64(this string encodedData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(encodedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_DecodeFrom64_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001E1E8 File Offset: 0x0001C3E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118280, XrefRangeEnd = 1118285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemoryStream ToASCIIStream(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToASCIIStream_Public_Static_MemoryStream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr3) : null;
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001E248 File Offset: 0x0001C448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118285, XrefRangeEnd = 1118290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemoryStream ToUTF8Stream(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToUTF8Stream_Public_Static_MemoryStream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr3) : null;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001E2A8 File Offset: 0x0001C4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118290, XrefRangeEnd = 1118309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SaveToTxt(this string aString, string aFilePath, Encoding anEncoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(aString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(aFilePath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anEncoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SaveToTxt_Public_Static_Void_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001E324 File Offset: 0x0001C524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118309, XrefRangeEnd = 1118329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LoadFromTxt(this string astring, string aFilePath, Encoding anEncoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(astring);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(aFilePath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anEncoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_LoadFromTxt_Public_Static_String_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001E3A8 File Offset: 0x0001C5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118329, XrefRangeEnd = 1118355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CamelToWords(this string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_CamelToWords_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001E3FC File Offset: 0x0001C5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118355, XrefRangeEnd = 1118367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveDiacritics(this string stIn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stIn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_RemoveDiacritics_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001E450 File Offset: 0x0001C650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118367, XrefRangeEnd = 1118378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char GetAccent(this string stIn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stIn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetAccent_Public_Static_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001E4A8 File Offset: 0x0001C6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118378, XrefRangeEnd = 1118382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDiacriticsed(this string stIn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stIn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_IsDiacriticsed_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001E500 File Offset: 0x0001C700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118382, XrefRangeEnd = 1118393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FixNewLine(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FixNewLine_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0001E554 File Offset: 0x0001C754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118393, XrefRangeEnd = 1118408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveNewLine(this string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_RemoveNewLine_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0001E5A8 File Offset: 0x0001C7A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118408, XrefRangeEnd = 1118416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string StripTagsRegex(this string source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_StripTagsRegex_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001E5FC File Offset: 0x0001C7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118416, XrefRangeEnd = 1118424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string StripTagsCharArray(this string source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_StripTagsCharArray_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001E650 File Offset: 0x0001C850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118424, XrefRangeEnd = 1118434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray Split(this string s, string separator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001E6C8 File Offset: 0x0001C8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118434, XrefRangeEnd = 1118436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OccurenceCount(this string str, string val)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(val);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_OccurenceCount_Public_Static_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001E738 File Offset: 0x0001C938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118436, XrefRangeEnd = 1118437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NthIndexOf(this string target, string value, int n)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_NthIndexOf_Public_Static_Int32_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001E7BC File Offset: 0x0001C9BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118437, XrefRangeEnd = 1118438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Contains(this string source, string toCheck, StringComparison comp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Contains_Public_Static_Boolean_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001E840 File Offset: 0x0001CA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118438, XrefRangeEnd = 1118460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawWaveGraph(this Texture2D text, AudioClip anAudioClip, Color aColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anAudioClip);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_DrawWaveGraph_Public_Static_Void_Texture2D_AudioClip_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001E8B8 File Offset: 0x0001CAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118460, XrefRangeEnd = 1118475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearTexture(this Texture2D text, Color aColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ClearTexture_Public_Static_Void_Texture2D_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001E918 File Offset: 0x0001CB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118475, XrefRangeEnd = 1118484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlipPixelsHorizontally(this Texture2D text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FlipPixelsHorizontally_Public_Static_Void_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001E964 File Offset: 0x0001CB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118484, XrefRangeEnd = 1118493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlipPixelsVertically(this Texture2D text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FlipPixelsVertically_Public_Static_Void_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1118502, RefRangeEnd = 1118504, XrefRangeStart = 1118493, XrefRangeEnd = 1118502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Reset(this Transform t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Reset_Public_Static_Void_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001E9FC File Offset: 0x0001CBFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118504, XrefRangeEnd = 1118510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasParent(this Transform t, Transform parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_HasParent_Public_Static_Boolean_Transform_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1118528, RefRangeEnd = 1118529, XrefRangeStart = 1118510, XrefRangeEnd = 1118528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform Search(this Transform target, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_Search_Public_Static_Transform_Transform_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001EAE4 File Offset: 0x0001CCE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1118547, RefRangeEnd = 1118548, XrefRangeStart = 1118529, XrefRangeEnd = 1118547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform SearchEndsWith(this Transform target, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SearchEndsWith_Public_Static_Transform_Transform_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1118566, RefRangeEnd = 1118567, XrefRangeStart = 1118548, XrefRangeEnd = 1118566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform SearchStartsWith(this Transform target, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SearchStartsWith_Public_Static_Transform_Transform_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001EBD4 File Offset: 0x0001CDD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1118625, RefRangeEnd = 1118626, XrefRangeStart = 1118567, XrefRangeEnd = 1118625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CenterPivot(this Transform transform, bool recursive, bool twoD)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref twoD;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_CenterPivot_Public_Static_Void_Transform_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001EC44 File Offset: 0x0001CE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118626, XrefRangeEnd = 1118636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LookAt2D(this Transform t, Transform target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_LookAt2D_Public_Static_Void_Transform_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118636, XrefRangeEnd = 1118642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LookAt2D(this Transform t, Vector3 target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_LookAt2D_Public_Static_Void_Transform_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001ED08 File Offset: 0x0001CF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118642, XrefRangeEnd = 1118662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CorrectPixelPosition(this Transform transform, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_CorrectPixelPosition_Public_Static_Void_Transform_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001ED6C File Offset: 0x0001CF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118662, XrefRangeEnd = 1118688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CeilPixelPosition(this Transform transform, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_CeilPixelPosition_Public_Static_Void_Transform_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118688, XrefRangeEnd = 1118714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FloorPixelPosition(this Transform transform, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_FloorPixelPosition_Public_Static_Void_Transform_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001EE34 File Offset: 0x0001D034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118714, XrefRangeEnd = 1118734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPixelPosition(this Transform target, Vector2 pixels, float layer, Space space = Space.World, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref space;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetPixelPosition_Public_Static_Void_Transform_Vector2_Single_Space_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001EED0 File Offset: 0x0001D0D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118734, XrefRangeEnd = 1118754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GetPixelPosition(this Transform target, Space space = Space.World, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref space;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_GetPixelPosition_Public_Static_Vector3_Transform_Space_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001EF54 File Offset: 0x0001D154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118754, XrefRangeEnd = 1118767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 WorldToCanvas(this Canvas canvas, Vector3 world_position, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref world_position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_WorldToCanvas_Public_Static_Vector2_Canvas_Vector3_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001EFD8 File Offset: 0x0001D1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118767, XrefRangeEnd = 1118780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 WorldToCanvasPosition(this Canvas canvas, Vector3 worldPosition, Camera camera = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_WorldToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001F05C File Offset: 0x0001D25C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118780, XrefRangeEnd = 1118789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ScreenToCanvasPosition(this Canvas canvas, Vector3 screenPosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ScreenToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001F0C8 File Offset: 0x0001D2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118789, XrefRangeEnd = 1118793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ViewportToCanvasPosition(this Canvas canvas, Vector3 viewportPosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewportPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ViewportToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001F134 File Offset: 0x0001D334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118793, XrefRangeEnd = 1118796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ToIntVector3(this Vector3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToIntVector3_Public_Static_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001F188 File Offset: 0x0001D388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118796, XrefRangeEnd = 1118798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ToIntXYVector3(this Vector3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToIntXYVector3_Public_Static_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118798, XrefRangeEnd = 1118800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ToRoundVector2(this Vector2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToRoundVector2_Public_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F230 File Offset: 0x0001D430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118800, XrefRangeEnd = 1118808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ToCeilVector2(this Vector2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToCeilVector2_Public_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F284 File Offset: 0x0001D484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118808, XrefRangeEnd = 1118810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ToFloorVector2(this Vector2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToFloorVector2_Public_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001F2D8 File Offset: 0x0001D4D8
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1031148, RefRangeEnd = 1031163, XrefRangeStart = 1031148, XrefRangeEnd = 1031163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ToVector2(this Vector3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToVector2_Public_Static_Vector2_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001F32C File Offset: 0x0001D52C
		[CallerCount(0)]
		public unsafe static Vector3 ToVector3(this Vector2 v, float z = 0f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToVector3_Public_Static_Vector3_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001F394 File Offset: 0x0001D594
		[CallerCount(0)]
		public unsafe static Vector3 SetLayer(this Vector3 v, float layer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetLayer_Public_Static_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001F3FC File Offset: 0x0001D5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118810, XrefRangeEnd = 1118832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToStringCSV(this Vector3 vct)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vct;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ToStringCSV_Public_Static_String_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001F44C File Offset: 0x0001D64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118832, XrefRangeEnd = 1118833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ParseCSV(this Vector3 vct, string aStringVector, Vector3 aDefaultVector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vct;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(aStringVector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDefaultVector;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_ParseCSV_Public_Static_Vector3_Vector3_String_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001F4CC File Offset: 0x0001D6CC
		[CallerCount(0)]
		public unsafe static Vector2 SetX(this Vector2 v, float x)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetX_Public_Static_Vector2_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001F534 File Offset: 0x0001D734
		[CallerCount(0)]
		public unsafe static Vector2 SetY(this Vector2 v, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetY_Public_Static_Vector2_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001F59C File Offset: 0x0001D79C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1118833, RefRangeEnd = 1118834, XrefRangeStart = 1118833, XrefRangeEnd = 1118833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 SetX(this Vector3 v, float x)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetX_Public_Static_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001F604 File Offset: 0x0001D804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1118834, RefRangeEnd = 1118835, XrefRangeStart = 1118834, XrefRangeEnd = 1118834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 SetY(this Vector3 v, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetY_Public_Static_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001F66C File Offset: 0x0001D86C
		[CallerCount(0)]
		public unsafe static Vector3 SetZ(this Vector3 v, float z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SetZ_Public_Static_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001F6D4 File Offset: 0x0001D8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118835, XrefRangeEnd = 1118839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 SnapCalculate(this Vector2 p, Vector2 s)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_SnapCalculate_Public_Static_Vector2_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001F73C File Offset: 0x0001D93C
		[CallerCount(0)]
		public unsafe static bool HasError(this UnityWebRequest.Result r)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_HasError_Public_Static_Boolean_Result_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001F790 File Offset: 0x0001D990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118839, XrefRangeEnd = 1118840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasError(this UnityWebRequest r)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.NativeMethodInfoPtr_HasError_Public_Static_Boolean_UnityWebRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
		// Note: this type is marked as 'beforefieldinit'.
		static ForieroEngineExtensions()
		{
			Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Extensions", "ForieroEngineExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr);
			ForieroEngineExtensions.NativeFieldInfoPtr_hex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "hex");
			ForieroEngineExtensions.NativeFieldInfoPtr_cachedEnums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "cachedEnums");
			ForieroEngineExtensions.NativeFieldInfoPtr_RandomGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "RandomGenerator");
			ForieroEngineExtensions.NativeFieldInfoPtr_apostrophe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "apostrophe");
			ForieroEngineExtensions.NativeFieldInfoPtr_apostrophes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "apostrophes");
			ForieroEngineExtensions.NativeMethodInfoPtr_ToSByte_Public_Static_Il2CppStructArray_1_SByte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663856);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToByte_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663857);
			ForieroEngineExtensions.NativeMethodInfoPtr_Split_Public_Static_List_1_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663858);
			ForieroEngineExtensions.NativeMethodInfoPtr_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663859);
			ForieroEngineExtensions.NativeMethodInfoPtr_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663860);
			ForieroEngineExtensions.NativeMethodInfoPtr_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663861);
			ForieroEngineExtensions.NativeMethodInfoPtr_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663862);
			ForieroEngineExtensions.NativeMethodInfoPtr_AddLast_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663863);
			ForieroEngineExtensions.NativeMethodInfoPtr_AddFirst_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663864);
			ForieroEngineExtensions.NativeMethodInfoPtr_Log_Public_Static_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663865);
			ForieroEngineExtensions.NativeMethodInfoPtr_LogWarning_Public_Static_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663866);
			ForieroEngineExtensions.NativeMethodInfoPtr_LogError_Public_Static_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663867);
			ForieroEngineExtensions.NativeMethodInfoPtr_Slice_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663868);
			ForieroEngineExtensions.NativeMethodInfoPtr_Random_Public_Static_T_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663869);
			ForieroEngineExtensions.NativeMethodInfoPtr_PlayOneShotDelayed_Public_Static_IEnumerator_AudioSource_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663870);
			ForieroEngineExtensions.NativeMethodInfoPtr_PlatformAudioType_Public_Static_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663871);
			ForieroEngineExtensions.NativeMethodInfoPtr_PlatformAudioExtension_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663872);
			ForieroEngineExtensions.NativeMethodInfoPtr_PlatformRuntimeAudioExtension_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663873);
			ForieroEngineExtensions.NativeMethodInfoPtr_PlatformFileProtocol_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663874);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToDecibel_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663875);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToLinear_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663876);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToBuffer_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663877);
			ForieroEngineExtensions.NativeMethodInfoPtr_Pixel2Units2D_Public_Static_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663878);
			ForieroEngineExtensions.NativeMethodInfoPtr_Unit2Pixels2D_Public_Static_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663879);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToWorldSize_Public_Static_Vector2_Camera_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663880);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToScreenSize_Public_Static_Vector2_Camera_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663881);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToScreenRect_Public_Static_Rect_Camera_Renderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663882);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToWorldRect_Public_Static_Rect_Camera_Renderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663883);
			ForieroEngineExtensions.NativeMethodInfoPtr_EdgePosition_Public_Static_Vector3_Camera_TextAnchor_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663884);
			ForieroEngineExtensions.NativeMethodInfoPtr_IndexInRange_Public_Static_Boolean_IList_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663885);
			ForieroEngineExtensions.NativeMethodInfoPtr_Shuffle_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663886);
			ForieroEngineExtensions.NativeMethodInfoPtr_SortByValue_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663887);
			ForieroEngineExtensions.NativeMethodInfoPtr_SortByKey_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663888);
			ForieroEngineExtensions.NativeMethodInfoPtr_Shuffle_Public_Static_Void_IList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663889);
			ForieroEngineExtensions.NativeMethodInfoPtr_PeekOrDefault_Public_Static_T_Queue_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663890);
			ForieroEngineExtensions.NativeMethodInfoPtr_R_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663891);
			ForieroEngineExtensions.NativeMethodInfoPtr_G_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663892);
			ForieroEngineExtensions.NativeMethodInfoPtr_B_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663893);
			ForieroEngineExtensions.NativeMethodInfoPtr_A_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663894);
			ForieroEngineExtensions.NativeMethodInfoPtr_IntToHex_Public_Static_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663895);
			ForieroEngineExtensions.NativeMethodInfoPtr_HexToInt_Public_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663896);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToHex_Public_Static_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663897);
			ForieroEngineExtensions.NativeMethodInfoPtr_HexToColor_Public_Static_Color_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663898);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToHex_Public_Static_String_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663899);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToColor_Public_Static_Color_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663900);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToColor32_Public_Static_Color32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663901);
			ForieroEngineExtensions.NativeMethodInfoPtr_Saturation_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663902);
			ForieroEngineExtensions.NativeMethodInfoPtr_Saturation_Public_Static_Single_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663903);
			ForieroEngineExtensions.NativeMethodInfoPtr_Brightness_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663904);
			ForieroEngineExtensions.NativeMethodInfoPtr_Brightness_Public_Static_Single_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663905);
			ForieroEngineExtensions.NativeMethodInfoPtr_Hue_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663906);
			ForieroEngineExtensions.NativeMethodInfoPtr_Hue_Public_Static_Single_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663907);
			ForieroEngineExtensions.NativeMethodInfoPtr_Alfa_Public_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663908);
			ForieroEngineExtensions.NativeMethodInfoPtr_IsEnum_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663909);
			ForieroEngineExtensions.NativeMethodInfoPtr_IsValueType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663910);
			ForieroEngineExtensions.NativeMethodInfoPtr_IsAssignableFrom_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663911);
			ForieroEngineExtensions.NativeMethodInfoPtr_FireAction_Public_Static_FireCoroutine_MonoBehaviour_Single_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663912);
			ForieroEngineExtensions.NativeMethodInfoPtr_FireAction_Public_Static_FireCoroutine_MonoBehaviour_Int32_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663913);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToStringCached_Public_Static_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663914);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663915);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetInterfaceComponent_Public_Static_I_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663916);
			ForieroEngineExtensions.NativeMethodInfoPtr_FindObjectsOfInterface_Public_Static_List_1_I_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663917);
			ForieroEngineExtensions.NativeMethodInfoPtr_AddOrGetComponent_Public_Static_T_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663918);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetComponentUltimate_Public_Static_T_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663919);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetComponentsUltimate_Public_Static_Il2CppArrayBase_1_T_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663920);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetSafeComponent_Public_Static_T_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663921);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetRenderer_Public_Static_Void_GameObject_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663922);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetCollider_Public_Static_Void_GameObject_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663923);
			ForieroEngineExtensions.NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663924);
			ForieroEngineExtensions.NativeMethodInfoPtr_Add_Public_Static_GameObject_GameObject_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663925);
			ForieroEngineExtensions.NativeMethodInfoPtr_TakeOrDefault_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663926);
			ForieroEngineExtensions.NativeMethodInfoPtr_RandomOrDefault_Public_Static_T_IEnumerable_1_T_Func_2_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663927);
			ForieroEngineExtensions.NativeMethodInfoPtr_RandomOrDefault_Public_Static_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663928);
			ForieroEngineExtensions.NativeMethodInfoPtr_GreatestCommonDivider_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663929);
			ForieroEngineExtensions.NativeMethodInfoPtr_Radians_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663930);
			ForieroEngineExtensions.NativeMethodInfoPtr_Degrees_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663931);
			ForieroEngineExtensions.NativeMethodInfoPtr_Cos_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663932);
			ForieroEngineExtensions.NativeMethodInfoPtr_Sin_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663933);
			ForieroEngineExtensions.NativeMethodInfoPtr_Tan_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663934);
			ForieroEngineExtensions.NativeMethodInfoPtr_CloneBinaryFormater_Public_Static_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663935);
			ForieroEngineExtensions.NativeMethodInfoPtr_CloneNewtonsoftJson_Public_Static_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663936);
			ForieroEngineExtensions.NativeMethodInfoPtr_CloneUnityJson_Public_Static_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663937);
			ForieroEngineExtensions.NativeMethodInfoPtr_isLinux_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663938);
			ForieroEngineExtensions.NativeMethodInfoPtr_FixOSPath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663939);
			ForieroEngineExtensions.NativeMethodInfoPtr_FixAssetsPath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663940);
			ForieroEngineExtensions.NativeMethodInfoPtr_PrependPersistentPath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663941);
			ForieroEngineExtensions.NativeMethodInfoPtr_Distance_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663942);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663943);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663944);
			ForieroEngineExtensions.NativeMethodInfoPtr_Distance_Public_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663945);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToBool_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663946);
			ForieroEngineExtensions.NativeMethodInfoPtr_Add_Public_Static_Rect_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663947);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToStringCSV_Public_Static_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663948);
			ForieroEngineExtensions.NativeMethodInfoPtr_ParseCSV_Public_Static_Rect_Rect_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663949);
			ForieroEngineExtensions.NativeMethodInfoPtr_StayInAppWindow_Public_Static_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663950);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetCanvas_Public_Static_Canvas_RectTransform_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663951);
			ForieroEngineExtensions.NativeMethodInfoPtr_Reset_Public_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663952);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetDefaultScale_Public_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663953);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetPivotAndAnchors_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663954);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetAnchors_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663955);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetSize_Public_Static_Vector2_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663956);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetWidth_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663957);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetHeight_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663958);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetPositionOfPivot_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663959);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetLeftBottomPosition_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663960);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetLeftTopPosition_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663961);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetRightBottomPosition_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663962);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetRightTopPosition_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663963);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetSize_Public_Static_Void_RectTransform_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663964);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetWidth_Public_Static_Void_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663965);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetHeight_Public_Static_Void_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663966);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetScreenCoordinatesOfCorners_Public_Static_Rect_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663967);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetPixelPositionOfRect_Public_Static_Vector2_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663968);
			ForieroEngineExtensions.NativeMethodInfoPtr_ResizeToScreen_Public_Static_Void_SpriteRenderer_ScreenStretch_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663969);
			ForieroEngineExtensions.NativeMethodInfoPtr_UnifyApostrophes_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663970);
			ForieroEngineExtensions.NativeMethodInfoPtr_UnifyCarriageReturnCR_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663971);
			ForieroEngineExtensions.NativeMethodInfoPtr_UnifyLineFeedLF_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663972);
			ForieroEngineExtensions.NativeMethodInfoPtr_UnifyCarriageReturnCRLineFeedLF_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663973);
			ForieroEngineExtensions.NativeMethodInfoPtr_UnifyApostrophe_Public_Static_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663974);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetLast_Public_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663975);
			ForieroEngineExtensions.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663976);
			ForieroEngineExtensions.NativeMethodInfoPtr_DumpCharType_Public_Static_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663977);
			ForieroEngineExtensions.NativeMethodInfoPtr_EncodeTo64_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663978);
			ForieroEngineExtensions.NativeMethodInfoPtr_DecodeFrom64_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663979);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToASCIIStream_Public_Static_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663980);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToUTF8Stream_Public_Static_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663981);
			ForieroEngineExtensions.NativeMethodInfoPtr_SaveToTxt_Public_Static_Void_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663982);
			ForieroEngineExtensions.NativeMethodInfoPtr_LoadFromTxt_Public_Static_String_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663983);
			ForieroEngineExtensions.NativeMethodInfoPtr_CamelToWords_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663984);
			ForieroEngineExtensions.NativeMethodInfoPtr_RemoveDiacritics_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663985);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetAccent_Public_Static_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663986);
			ForieroEngineExtensions.NativeMethodInfoPtr_IsDiacriticsed_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663987);
			ForieroEngineExtensions.NativeMethodInfoPtr_FixNewLine_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663988);
			ForieroEngineExtensions.NativeMethodInfoPtr_RemoveNewLine_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663989);
			ForieroEngineExtensions.NativeMethodInfoPtr_StripTagsRegex_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663990);
			ForieroEngineExtensions.NativeMethodInfoPtr_StripTagsCharArray_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663991);
			ForieroEngineExtensions.NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663992);
			ForieroEngineExtensions.NativeMethodInfoPtr_OccurenceCount_Public_Static_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663993);
			ForieroEngineExtensions.NativeMethodInfoPtr_NthIndexOf_Public_Static_Int32_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663994);
			ForieroEngineExtensions.NativeMethodInfoPtr_Contains_Public_Static_Boolean_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663995);
			ForieroEngineExtensions.NativeMethodInfoPtr_DrawWaveGraph_Public_Static_Void_Texture2D_AudioClip_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663996);
			ForieroEngineExtensions.NativeMethodInfoPtr_ClearTexture_Public_Static_Void_Texture2D_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663997);
			ForieroEngineExtensions.NativeMethodInfoPtr_FlipPixelsHorizontally_Public_Static_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663998);
			ForieroEngineExtensions.NativeMethodInfoPtr_FlipPixelsVertically_Public_Static_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100663999);
			ForieroEngineExtensions.NativeMethodInfoPtr_Reset_Public_Static_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664000);
			ForieroEngineExtensions.NativeMethodInfoPtr_HasParent_Public_Static_Boolean_Transform_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664001);
			ForieroEngineExtensions.NativeMethodInfoPtr_Search_Public_Static_Transform_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664002);
			ForieroEngineExtensions.NativeMethodInfoPtr_SearchEndsWith_Public_Static_Transform_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664003);
			ForieroEngineExtensions.NativeMethodInfoPtr_SearchStartsWith_Public_Static_Transform_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664004);
			ForieroEngineExtensions.NativeMethodInfoPtr_CenterPivot_Public_Static_Void_Transform_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664005);
			ForieroEngineExtensions.NativeMethodInfoPtr_LookAt2D_Public_Static_Void_Transform_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664006);
			ForieroEngineExtensions.NativeMethodInfoPtr_LookAt2D_Public_Static_Void_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664007);
			ForieroEngineExtensions.NativeMethodInfoPtr_CorrectPixelPosition_Public_Static_Void_Transform_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664008);
			ForieroEngineExtensions.NativeMethodInfoPtr_CeilPixelPosition_Public_Static_Void_Transform_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664009);
			ForieroEngineExtensions.NativeMethodInfoPtr_FloorPixelPosition_Public_Static_Void_Transform_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664010);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetPixelPosition_Public_Static_Void_Transform_Vector2_Single_Space_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664011);
			ForieroEngineExtensions.NativeMethodInfoPtr_GetPixelPosition_Public_Static_Vector3_Transform_Space_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664012);
			ForieroEngineExtensions.NativeMethodInfoPtr_WorldToCanvas_Public_Static_Vector2_Canvas_Vector3_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664013);
			ForieroEngineExtensions.NativeMethodInfoPtr_WorldToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664014);
			ForieroEngineExtensions.NativeMethodInfoPtr_ScreenToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664015);
			ForieroEngineExtensions.NativeMethodInfoPtr_ViewportToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664016);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToIntVector3_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664017);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToIntXYVector3_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664018);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToRoundVector2_Public_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664019);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToCeilVector2_Public_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664020);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToFloorVector2_Public_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664021);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToVector2_Public_Static_Vector2_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664022);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToVector3_Public_Static_Vector3_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664023);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetLayer_Public_Static_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664024);
			ForieroEngineExtensions.NativeMethodInfoPtr_ToStringCSV_Public_Static_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664025);
			ForieroEngineExtensions.NativeMethodInfoPtr_ParseCSV_Public_Static_Vector3_Vector3_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664026);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetX_Public_Static_Vector2_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664027);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetY_Public_Static_Vector2_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664028);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetX_Public_Static_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664029);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetY_Public_Static_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664030);
			ForieroEngineExtensions.NativeMethodInfoPtr_SetZ_Public_Static_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664031);
			ForieroEngineExtensions.NativeMethodInfoPtr_SnapCalculate_Public_Static_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664032);
			ForieroEngineExtensions.NativeMethodInfoPtr_HasError_Public_Static_Boolean_Result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664033);
			ForieroEngineExtensions.NativeMethodInfoPtr_HasError_Public_Static_Boolean_UnityWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, 100664034);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00004557 File Offset: 0x00002757
		public ForieroEngineExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00020678 File Offset: 0x0001E878
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00020698 File Offset: 0x0001E898
		public unsafe static string hex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.NativeFieldInfoPtr_hex, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.NativeFieldInfoPtr_hex, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000206B0 File Offset: 0x0001E8B0
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x000206DB File Offset: 0x0001E8DB
		public unsafe static Dictionary<Type, Dictionary<Enum, string>> cachedEnums
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.NativeFieldInfoPtr_cachedEnums, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, Dictionary<Enum, string>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.NativeFieldInfoPtr_cachedEnums, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x000206F0 File Offset: 0x0001E8F0
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0002071B File Offset: 0x0001E91B
		public unsafe static global::Il2CppSystem.Random RandomGenerator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.NativeFieldInfoPtr_RandomGenerator, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.NativeFieldInfoPtr_RandomGenerator, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00020730 File Offset: 0x0001E930
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0002074E File Offset: 0x0001E94E
		public unsafe static char apostrophe
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.NativeFieldInfoPtr_apostrophe, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.NativeFieldInfoPtr_apostrophe, (void*)(&value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00020760 File Offset: 0x0001E960
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0002078B File Offset: 0x0001E98B
		public unsafe static List<char> apostrophes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.NativeFieldInfoPtr_apostrophes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.NativeFieldInfoPtr_apostrophes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeFieldInfoPtr_hex;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeFieldInfoPtr_cachedEnums;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeFieldInfoPtr_RandomGenerator;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeFieldInfoPtr_apostrophe;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeFieldInfoPtr_apostrophes;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_Il2CppStructArray_1_SByte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_SByte_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Static_List_1_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_AddLast_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_AddFirst_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Static_Void_Il2CppArrayBase_1_T_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_LogWarning_Public_Static_Void_Il2CppArrayBase_1_T_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_LogError_Public_Static_Void_Il2CppArrayBase_1_T_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_Slice_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_Int32_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_Random_Public_Static_T_Il2CppArrayBase_1_T_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_PlayOneShotDelayed_Public_Static_IEnumerator_AudioSource_AudioClip_Single_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_PlatformAudioType_Public_Static_AudioType_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_PlatformAudioExtension_Public_Static_String_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_PlatformRuntimeAudioExtension_Public_Static_String_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_PlatformFileProtocol_Public_Static_String_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_ToDecibel_Public_Static_Single_Single_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_ToLinear_Public_Static_Single_Single_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_ToBuffer_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_Pixel2Units2D_Public_Static_Vector2_Camera_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_Unit2Pixels2D_Public_Static_Vector2_Camera_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_ToWorldSize_Public_Static_Vector2_Camera_Bounds_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_ToScreenSize_Public_Static_Vector2_Camera_Bounds_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_ToScreenRect_Public_Static_Rect_Camera_Renderer_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_ToWorldRect_Public_Static_Rect_Camera_Renderer_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_EdgePosition_Public_Static_Vector3_Camera_TextAnchor_Single_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_IndexInRange_Public_Static_Boolean_IList_1_T_Int32_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_SortByValue_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_SortByKey_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Public_Static_Void_IList_1_T_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_PeekOrDefault_Public_Static_T_Queue_1_T_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_R_Public_Static_Color_Color_Single_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_G_Public_Static_Color_Color_Single_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_B_Public_Static_Color_Color_Single_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_A_Public_Static_Color_Color_Single_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr_IntToHex_Public_Static_Char_Int32_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_HexToInt_Public_Static_Int32_Char_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_ToHex_Public_Static_String_Color_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_HexToColor_Public_Static_Color_String_Boolean_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_ToHex_Public_Static_String_Color32_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_ToColor_Public_Static_Color_String_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_ToColor32_Public_Static_Color32_String_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_Saturation_Public_Static_Color_Color_Single_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_Saturation_Public_Static_Single_Color_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_Brightness_Public_Static_Color_Color_Single_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_Brightness_Public_Static_Single_Color_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_Hue_Public_Static_Color_Color_Single_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_Hue_Public_Static_Single_Color_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_Alfa_Public_Static_Color_Color_Single_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_IsEnum_Public_Static_Boolean_Type_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_IsValueType_Public_Static_Boolean_Type_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_IsAssignableFrom_Public_Static_Boolean_Type_Type_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_FireAction_Public_Static_FireCoroutine_MonoBehaviour_Single_Action_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_FireAction_Public_Static_FireCoroutine_MonoBehaviour_Int32_Action_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_ToStringCached_Public_Static_String_T_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_ToInt_Public_Static_Int32_Enum_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_GetInterfaceComponent_Public_Static_I_GameObject_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_FindObjectsOfInterface_Public_Static_List_1_I_GameObject_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_AddOrGetComponent_Public_Static_T_GameObject_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentUltimate_Public_Static_T_GameObject_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentsUltimate_Public_Static_Il2CppArrayBase_1_T_GameObject_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_GetSafeComponent_Public_Static_T_GameObject_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderer_Public_Static_Void_GameObject_Boolean_Boolean_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_SetCollider_Public_Static_Void_GameObject_Boolean_Boolean_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_ChangeLayersRecursively_Public_Static_Void_GameObject_Int32_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_GameObject_GameObject_GameObject_Boolean_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_TakeOrDefault_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Int32_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_RandomOrDefault_Public_Static_T_IEnumerable_1_T_Func_2_T_Boolean_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_RandomOrDefault_Public_Static_T_IEnumerable_1_T_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_GreatestCommonDivider_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_Radians_Public_Static_Single_Single_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_Degrees_Public_Static_Single_Single_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_Cos_Public_Static_Single_Single_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_Sin_Public_Static_Single_Single_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_Tan_Public_Static_Single_Single_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_CloneBinaryFormater_Public_Static_T_T_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_CloneNewtonsoftJson_Public_Static_T_T_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_CloneUnityJson_Public_Static_T_T_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_isLinux_Public_Static_Boolean_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_FixOSPath_Public_Static_String_String_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_FixAssetsPath_Public_Static_String_String_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_PrependPersistentPath_Public_Static_String_String_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_Distance_Public_Static_Single_Single_Single_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_ToInt_Public_Static_Int32_Single_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_ToInt_Public_Static_Int32_Boolean_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_Distance_Public_Static_Single_Int32_Int32_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_ToBool_Public_Static_Boolean_Int32_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Rect_Rect_Rect_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_ToStringCSV_Public_Static_String_Rect_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_ParseCSV_Public_Static_Rect_Rect_String_Rect_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_StayInAppWindow_Public_Static_Rect_Rect_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_GetCanvas_Public_Static_Canvas_RectTransform_Boolean_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Static_Void_RectTransform_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultScale_Public_Static_Void_RectTransform_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_SetPivotAndAnchors_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_SetAnchors_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_GetSize_Public_Static_Vector2_RectTransform_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_GetWidth_Public_Static_Single_RectTransform_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_GetHeight_Public_Static_Single_RectTransform_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_SetPositionOfPivot_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_SetLeftBottomPosition_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_SetLeftTopPosition_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_SetRightBottomPosition_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_SetRightTopPosition_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_SetSize_Public_Static_Void_RectTransform_Vector2_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_SetWidth_Public_Static_Void_RectTransform_Single_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_SetHeight_Public_Static_Void_RectTransform_Single_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_GetScreenCoordinatesOfCorners_Public_Static_Rect_RectTransform_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_GetPixelPositionOfRect_Public_Static_Vector2_RectTransform_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_ResizeToScreen_Public_Static_Void_SpriteRenderer_ScreenStretch_Vector2_Camera_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_UnifyApostrophes_Public_Static_String_String_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_UnifyCarriageReturnCR_Public_Static_String_String_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_UnifyLineFeedLF_Public_Static_String_String_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_UnifyCarriageReturnCRLineFeedLF_Public_Static_String_String_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_UnifyApostrophe_Public_Static_Char_Char_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_GetLast_Public_Static_String_String_Int32_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_DumpCharType_Public_Static_String_Char_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_EncodeTo64_Public_Static_String_String_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_DecodeFrom64_Public_Static_String_String_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_ToASCIIStream_Public_Static_MemoryStream_String_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_ToUTF8Stream_Public_Static_MemoryStream_String_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_SaveToTxt_Public_Static_Void_String_String_Encoding_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromTxt_Public_Static_String_String_String_Encoding_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_CamelToWords_Public_Static_String_String_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDiacritics_Public_Static_String_String_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_GetAccent_Public_Static_Char_String_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_IsDiacriticsed_Public_Static_Boolean_String_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_FixNewLine_Public_Static_String_String_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_RemoveNewLine_Public_Static_String_String_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_StripTagsRegex_Public_Static_String_String_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_StripTagsCharArray_Public_Static_String_String_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_OccurenceCount_Public_Static_Int32_String_String_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_NthIndexOf_Public_Static_Int32_String_String_Int32_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Static_Boolean_String_String_StringComparison_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_DrawWaveGraph_Public_Static_Void_Texture2D_AudioClip_Color_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_ClearTexture_Public_Static_Void_Texture2D_Color_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_FlipPixelsHorizontally_Public_Static_Void_Texture2D_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_FlipPixelsVertically_Public_Static_Void_Texture2D_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Static_Void_Transform_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_HasParent_Public_Static_Boolean_Transform_Transform_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_Search_Public_Static_Transform_Transform_String_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_SearchEndsWith_Public_Static_Transform_Transform_String_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_SearchStartsWith_Public_Static_Transform_Transform_String_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_CenterPivot_Public_Static_Void_Transform_Boolean_Boolean_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_LookAt2D_Public_Static_Void_Transform_Transform_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_LookAt2D_Public_Static_Void_Transform_Vector3_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_CorrectPixelPosition_Public_Static_Void_Transform_Camera_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_CeilPixelPosition_Public_Static_Void_Transform_Camera_0;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr_FloorPixelPosition_Public_Static_Void_Transform_Camera_0;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr_SetPixelPosition_Public_Static_Void_Transform_Vector2_Single_Space_Camera_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_GetPixelPosition_Public_Static_Vector3_Transform_Space_Camera_0;

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr_WorldToCanvas_Public_Static_Vector2_Canvas_Vector3_Camera_0;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeMethodInfoPtr_WorldToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_Camera_0;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_0;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeMethodInfoPtr_ViewportToCanvasPosition_Public_Static_Vector3_Canvas_Vector3_0;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeMethodInfoPtr_ToIntVector3_Public_Static_Vector3_Vector3_0;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeMethodInfoPtr_ToIntXYVector3_Public_Static_Vector3_Vector3_0;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeMethodInfoPtr_ToRoundVector2_Public_Static_Vector2_Vector2_0;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeMethodInfoPtr_ToCeilVector2_Public_Static_Vector2_Vector2_0;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr_ToFloorVector2_Public_Static_Vector2_Vector2_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeMethodInfoPtr_ToVector2_Public_Static_Vector2_Vector3_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeMethodInfoPtr_ToVector3_Public_Static_Vector3_Vector2_Single_0;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeMethodInfoPtr_SetLayer_Public_Static_Vector3_Vector3_Single_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_ToStringCSV_Public_Static_String_Vector3_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_ParseCSV_Public_Static_Vector3_Vector3_String_Vector3_0;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeMethodInfoPtr_SetX_Public_Static_Vector2_Vector2_Single_0;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeMethodInfoPtr_SetY_Public_Static_Vector2_Vector2_Single_0;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeMethodInfoPtr_SetX_Public_Static_Vector3_Vector3_Single_0;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeMethodInfoPtr_SetY_Public_Static_Vector3_Vector3_Single_0;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeMethodInfoPtr_SetZ_Public_Static_Vector3_Vector3_Single_0;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeMethodInfoPtr_SnapCalculate_Public_Static_Vector2_Vector2_Vector2_0;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeMethodInfoPtr_HasError_Public_Static_Boolean_Result_0;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeMethodInfoPtr_HasError_Public_Static_Boolean_UnityWebRequest_0;

		// Token: 0x020000BB RID: 187
		[Serializable]
		[StructLayout(2)]
		public struct HSBColor
		{
			// Token: 0x06000649 RID: 1609 RVA: 0x000207A0 File Offset: 0x0001E9A0
			[CallerCount(461)]
			[CachedScanResults(RefRangeStart = 625163, RefRangeEnd = 625624, XrefRangeStart = 625163, XrefRangeEnd = 625624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HSBColor(float h, float s, float b, float a)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref h;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600064A RID: 1610 RVA: 0x00020820 File Offset: 0x0001EA20
			[CallerCount(0)]
			public unsafe HSBColor(float h, float s, float b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref h;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600064B RID: 1611 RVA: 0x0002088C File Offset: 0x0001EA8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116931, XrefRangeEnd = 1116934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HSBColor(Color col)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref col;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr__ctor_Public_Void_Color_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600064C RID: 1612 RVA: 0x000208D4 File Offset: 0x0001EAD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116934, XrefRangeEnd = 1116938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Color GetHue(Color color)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref color;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_GetHue_Public_Static_Color_Color_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600064D RID: 1613 RVA: 0x00020928 File Offset: 0x0001EB28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116938, XrefRangeEnd = 1116941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ForieroEngineExtensions.HSBColor FromColor(Color color)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref color;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_FromColor_Public_Static_HSBColor_Color_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x0002097C File Offset: 0x0001EB7C
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1116950, RefRangeEnd = 1116958, XrefRangeStart = 1116941, XrefRangeEnd = 1116950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Color ToColor(ForieroEngineExtensions.HSBColor hsbColor)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hsbColor;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_ToColor_Public_Static_Color_HSBColor_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x000209D0 File Offset: 0x0001EBD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116958, XrefRangeEnd = 1116959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Color ToColor()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_ToColor_Public_Color_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000650 RID: 1616 RVA: 0x00020A14 File Offset: 0x0001EC14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116959, XrefRangeEnd = 1116971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ForieroEngineExtensions.HSBColor Lerp(ForieroEngineExtensions.HSBColor a, ForieroEngineExtensions.HSBColor b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_Lerp_Public_Static_HSBColor_HSBColor_HSBColor_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000651 RID: 1617 RVA: 0x00020A90 File Offset: 0x0001EC90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116971, XrefRangeEnd = 1116974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void RGBToHSV(Color rgbColor, out float H, out float S, out float V)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rgbColor;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &H;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &S;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &V;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_RGBToHSV_Private_Static_Void_Color_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000652 RID: 1618 RVA: 0x00020B14 File Offset: 0x0001ED14
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1116974, RefRangeEnd = 1116987, XrefRangeStart = 1116974, XrefRangeEnd = 1116974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void RGBToHSVHelper(float offset, float dominantcolor, float colorone, float colortwo, out float H, out float S, out float V)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref offset;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dominantcolor;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorone;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colortwo;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &H;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &S;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &V;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_RGBToHSVHelper_Private_Static_Void_Single_Single_Single_Single_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000653 RID: 1619 RVA: 0x00020BD0 File Offset: 0x0001EDD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116987, XrefRangeEnd = 1116990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator ForieroEngineExtensions.HSBColor(Color color)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref color;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_HSBColor_Color_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000654 RID: 1620 RVA: 0x00020C24 File Offset: 0x0001EE24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116990, XrefRangeEnd = 1116993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator ForieroEngineExtensions.HSBColor(Color32 color)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref color;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_HSBColor_Color32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000655 RID: 1621 RVA: 0x00020C78 File Offset: 0x0001EE78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator Color(ForieroEngineExtensions.HSBColor hsb)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hsb;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_Color_HSBColor_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000656 RID: 1622 RVA: 0x00020CCC File Offset: 0x0001EECC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116993, XrefRangeEnd = 1116995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator Color32(ForieroEngineExtensions.HSBColor hsb)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hsb;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_Color32_HSBColor_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000657 RID: 1623 RVA: 0x00020D20 File Offset: 0x0001EF20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116995, XrefRangeEnd = 1117005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000658 RID: 1624 RVA: 0x00020D5C File Offset: 0x0001EF5C
			// Note: this type is marked as 'beforefieldinit'.
			static HSBColor()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "HSBColor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr);
				ForieroEngineExtensions.HSBColor.NativeFieldInfoPtr_h = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, "h");
				ForieroEngineExtensions.HSBColor.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, "s");
				ForieroEngineExtensions.HSBColor.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, "b");
				ForieroEngineExtensions.HSBColor.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, "a");
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664036);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664037);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr__ctor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664038);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_GetHue_Public_Static_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664039);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_FromColor_Public_Static_HSBColor_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664040);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_ToColor_Public_Static_Color_HSBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664041);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_ToColor_Public_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664042);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_Lerp_Public_Static_HSBColor_HSBColor_HSBColor_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664043);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_RGBToHSV_Private_Static_Void_Color_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664044);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_RGBToHSVHelper_Private_Static_Void_Single_Single_Single_Single_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664045);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_HSBColor_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664046);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_HSBColor_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664047);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_Color_HSBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664048);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_op_Implicit_Public_Static_Color32_HSBColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664049);
				ForieroEngineExtensions.HSBColor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, 100664050);
			}

			// Token: 0x06000659 RID: 1625 RVA: 0x00020F03 File Offset: 0x0001F103
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ForieroEngineExtensions.HSBColor>.NativeClassPtr, ref this));
			}

			// Token: 0x04000475 RID: 1141
			private static readonly IntPtr NativeFieldInfoPtr_h;

			// Token: 0x04000476 RID: 1142
			private static readonly IntPtr NativeFieldInfoPtr_s;

			// Token: 0x04000477 RID: 1143
			private static readonly IntPtr NativeFieldInfoPtr_b;

			// Token: 0x04000478 RID: 1144
			private static readonly IntPtr NativeFieldInfoPtr_a;

			// Token: 0x04000479 RID: 1145
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

			// Token: 0x0400047A RID: 1146
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_0;

			// Token: 0x0400047B RID: 1147
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_0;

			// Token: 0x0400047C RID: 1148
			private static readonly IntPtr NativeMethodInfoPtr_GetHue_Public_Static_Color_Color_0;

			// Token: 0x0400047D RID: 1149
			private static readonly IntPtr NativeMethodInfoPtr_FromColor_Public_Static_HSBColor_Color_0;

			// Token: 0x0400047E RID: 1150
			private static readonly IntPtr NativeMethodInfoPtr_ToColor_Public_Static_Color_HSBColor_0;

			// Token: 0x0400047F RID: 1151
			private static readonly IntPtr NativeMethodInfoPtr_ToColor_Public_Color_0;

			// Token: 0x04000480 RID: 1152
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Public_Static_HSBColor_HSBColor_HSBColor_Single_0;

			// Token: 0x04000481 RID: 1153
			private static readonly IntPtr NativeMethodInfoPtr_RGBToHSV_Private_Static_Void_Color_byref_Single_byref_Single_byref_Single_0;

			// Token: 0x04000482 RID: 1154
			private static readonly IntPtr NativeMethodInfoPtr_RGBToHSVHelper_Private_Static_Void_Single_Single_Single_Single_byref_Single_byref_Single_byref_Single_0;

			// Token: 0x04000483 RID: 1155
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_HSBColor_Color_0;

			// Token: 0x04000484 RID: 1156
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_HSBColor_Color32_0;

			// Token: 0x04000485 RID: 1157
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Color_HSBColor_0;

			// Token: 0x04000486 RID: 1158
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Color32_HSBColor_0;

			// Token: 0x04000487 RID: 1159
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x04000488 RID: 1160
			[FieldOffset(0)]
			public float h;

			// Token: 0x04000489 RID: 1161
			[FieldOffset(4)]
			public float s;

			// Token: 0x0400048A RID: 1162
			[FieldOffset(8)]
			public float b;

			// Token: 0x0400048B RID: 1163
			[FieldOffset(12)]
			public float a;
		}

		// Token: 0x020000BC RID: 188
		public class FireCoroutine : global::Il2CppSystem.Object
		{
			// Token: 0x0600065A RID: 1626 RVA: 0x00020F18 File Offset: 0x0001F118
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117020, XrefRangeEnd = 1117030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FireCoroutine(MonoBehaviour m, int frameDelay, Action onFire)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameDelay;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFire);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr__ctor_Public_Void_MonoBehaviour_Int32_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065B RID: 1627 RVA: 0x00020FA8 File Offset: 0x0001F1A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117030, XrefRangeEnd = 1117040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FireCoroutine(MonoBehaviour m, float delay, Action onFire)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFire);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr__ctor_Public_Void_MonoBehaviour_Single_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065C RID: 1628 RVA: 0x00021038 File Offset: 0x0001F238
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 736008, RefRangeEnd = 736022, XrefRangeStart = 736008, XrefRangeEnd = 736022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Pause()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065D RID: 1629 RVA: 0x0002107C File Offset: 0x0001F27C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 728924, RefRangeEnd = 728925, XrefRangeStart = 728924, XrefRangeEnd = 728925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Continue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_Continue_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065E RID: 1630 RVA: 0x000210C0 File Offset: 0x0001F2C0
			[CallerCount(0)]
			public unsafe void Kill()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_Kill_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065F RID: 1631 RVA: 0x00021104 File Offset: 0x0001F304
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117040, XrefRangeEnd = 1117046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator FireFloatDelay(float delay, Action onFire)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref delay;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFire);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_FireFloatDelay_Private_IEnumerator_Single_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000660 RID: 1632 RVA: 0x00021184 File Offset: 0x0001F384
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117046, XrefRangeEnd = 1117052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator FireFrameDelay(int frameDelay, Action onFire)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref frameDelay;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFire);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_FireFrameDelay_Private_IEnumerator_Int32_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000661 RID: 1633 RVA: 0x00021204 File Offset: 0x0001F404
			// Note: this type is marked as 'beforefieldinit'.
			static FireCoroutine()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "FireCoroutine");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr);
				ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_monoBehaviour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, "monoBehaviour");
				ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, "paused");
				ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_killed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, "killed");
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr__ctor_Public_Void_MonoBehaviour_Int32_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664051);
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr__ctor_Public_Void_MonoBehaviour_Single_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664052);
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664053);
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_Continue_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664054);
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_Kill_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664055);
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_FireFloatDelay_Private_IEnumerator_Single_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664056);
				ForieroEngineExtensions.FireCoroutine.NativeMethodInfoPtr_FireFrameDelay_Private_IEnumerator_Int32_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, 100664057);
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x00004557 File Offset: 0x00002757
			public FireCoroutine(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000663 RID: 1635 RVA: 0x000212F8 File Offset: 0x0001F4F8
			// (set) Token: 0x06000664 RID: 1636 RVA: 0x0002132C File Offset: 0x0001F52C
			public unsafe MonoBehaviour monoBehaviour
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_monoBehaviour);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBehaviour>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_monoBehaviour), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000665 RID: 1637 RVA: 0x00021354 File Offset: 0x0001F554
			// (set) Token: 0x06000666 RID: 1638 RVA: 0x0002137C File Offset: 0x0001F57C
			public unsafe bool paused
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_paused);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_paused)) = value;
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000667 RID: 1639 RVA: 0x000213A0 File Offset: 0x0001F5A0
			// (set) Token: 0x06000668 RID: 1640 RVA: 0x000213C8 File Offset: 0x0001F5C8
			public unsafe bool killed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_killed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine.NativeFieldInfoPtr_killed)) = value;
				}
			}

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeFieldInfoPtr_monoBehaviour;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeFieldInfoPtr_paused;

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeFieldInfoPtr_killed;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MonoBehaviour_Int32_Action_0;

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MonoBehaviour_Single_Action_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Void_0;

			// Token: 0x04000493 RID: 1171
			private static readonly IntPtr NativeMethodInfoPtr_Kill_Public_Void_0;

			// Token: 0x04000494 RID: 1172
			private static readonly IntPtr NativeMethodInfoPtr_FireFloatDelay_Private_IEnumerator_Single_Action_0;

			// Token: 0x04000495 RID: 1173
			private static readonly IntPtr NativeMethodInfoPtr_FireFrameDelay_Private_IEnumerator_Int32_Action_0;

			// Token: 0x020000BD RID: 189
			[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/FireCoroutine/<FireFloatDelay>d__8")]
			public sealed class _FireFloatDelay_d__8 : global::Il2CppSystem.Object
			{
				// Token: 0x06000669 RID: 1641 RVA: 0x000213EC File Offset: 0x0001F5EC
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _FireFloatDelay_d__8(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600066A RID: 1642 RVA: 0x0002144C File Offset: 0x0001F64C
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600066B RID: 1643 RVA: 0x00021490 File Offset: 0x0001F690
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117005, XrefRangeEnd = 1117007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x17000176 RID: 374
				// (get) Token: 0x0600066C RID: 1644 RVA: 0x000214E0 File Offset: 0x0001F6E0
				public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x0600066D RID: 1645 RVA: 0x00021538 File Offset: 0x0001F738
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117007, XrefRangeEnd = 1117013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000177 RID: 375
				// (get) Token: 0x0600066E RID: 1646 RVA: 0x0002157C File Offset: 0x0001F77C
				public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x0600066F RID: 1647 RVA: 0x000215D4 File Offset: 0x0001F7D4
				// Note: this type is marked as 'beforefieldinit'.
				static _FireFloatDelay_d__8()
				{
					Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, "<FireFloatDelay>d__8");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr);
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, "<>1__state");
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, "<>2__current");
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Public_FireCoroutine_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, "<>4__this");
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, "delay");
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_onFire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, "onFire");
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, 100664058);
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, 100664059);
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, 100664060);
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, 100664061);
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, 100664062);
					ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8>.NativeClassPtr, 100664063);
				}

				// Token: 0x06000670 RID: 1648 RVA: 0x00004557 File Offset: 0x00002757
				public _FireFloatDelay_d__8(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000171 RID: 369
				// (get) Token: 0x06000671 RID: 1649 RVA: 0x000216DC File Offset: 0x0001F8DC
				// (set) Token: 0x06000672 RID: 1650 RVA: 0x00021704 File Offset: 0x0001F904
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x17000172 RID: 370
				// (get) Token: 0x06000673 RID: 1651 RVA: 0x00021728 File Offset: 0x0001F928
				// (set) Token: 0x06000674 RID: 1652 RVA: 0x0002175C File Offset: 0x0001F95C
				public unsafe global::Il2CppSystem.Object field_Private_Object_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Private_Object_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000173 RID: 371
				// (get) Token: 0x06000675 RID: 1653 RVA: 0x00021784 File Offset: 0x0001F984
				// (set) Token: 0x06000676 RID: 1654 RVA: 0x000217B8 File Offset: 0x0001F9B8
				public unsafe ForieroEngineExtensions.FireCoroutine field_Public_FireCoroutine_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Public_FireCoroutine_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.FireCoroutine>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_field_Public_FireCoroutine_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000174 RID: 372
				// (get) Token: 0x06000677 RID: 1655 RVA: 0x000217E0 File Offset: 0x0001F9E0
				// (set) Token: 0x06000678 RID: 1656 RVA: 0x00021808 File Offset: 0x0001FA08
				public unsafe float delay
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_delay);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_delay)) = value;
					}
				}

				// Token: 0x17000175 RID: 373
				// (get) Token: 0x06000679 RID: 1657 RVA: 0x0002182C File Offset: 0x0001FA2C
				// (set) Token: 0x0600067A RID: 1658 RVA: 0x00021860 File Offset: 0x0001FA60
				public unsafe Action onFire
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_onFire);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFloatDelay_d__8.NativeFieldInfoPtr_onFire), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000496 RID: 1174
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x04000497 RID: 1175
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

				// Token: 0x04000498 RID: 1176
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_FireCoroutine_0;

				// Token: 0x04000499 RID: 1177
				private static readonly IntPtr NativeFieldInfoPtr_delay;

				// Token: 0x0400049A RID: 1178
				private static readonly IntPtr NativeFieldInfoPtr_onFire;

				// Token: 0x0400049B RID: 1179
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x0400049C RID: 1180
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x0400049D RID: 1181
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x0400049E RID: 1182
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x0400049F RID: 1183
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x040004A0 RID: 1184
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}

			// Token: 0x020000BE RID: 190
			[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/FireCoroutine/<FireFrameDelay>d__9")]
			public sealed class _FireFrameDelay_d__9 : global::Il2CppSystem.Object
			{
				// Token: 0x0600067B RID: 1659 RVA: 0x00021888 File Offset: 0x0001FA88
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _FireFrameDelay_d__9(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600067C RID: 1660 RVA: 0x000218E8 File Offset: 0x0001FAE8
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600067D RID: 1661 RVA: 0x0002192C File Offset: 0x0001FB2C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117013, XrefRangeEnd = 1117014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x1700017D RID: 381
				// (get) Token: 0x0600067E RID: 1662 RVA: 0x0002197C File Offset: 0x0001FB7C
				public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x0600067F RID: 1663 RVA: 0x000219D4 File Offset: 0x0001FBD4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117014, XrefRangeEnd = 1117020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x1700017E RID: 382
				// (get) Token: 0x06000680 RID: 1664 RVA: 0x00021A18 File Offset: 0x0001FC18
				public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x06000681 RID: 1665 RVA: 0x00021A70 File Offset: 0x0001FC70
				// Note: this type is marked as 'beforefieldinit'.
				static _FireFrameDelay_d__9()
				{
					Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine>.NativeClassPtr, "<FireFrameDelay>d__9");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr);
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, "<>1__state");
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, "<>2__current");
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Public_FireCoroutine_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, "<>4__this");
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_frameDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, "frameDelay");
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_onFire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, "onFire");
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, 100664064);
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, 100664065);
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, 100664066);
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, 100664067);
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, 100664068);
					ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9>.NativeClassPtr, 100664069);
				}

				// Token: 0x06000682 RID: 1666 RVA: 0x00004557 File Offset: 0x00002757
				public _FireFrameDelay_d__9(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000178 RID: 376
				// (get) Token: 0x06000683 RID: 1667 RVA: 0x00021B78 File Offset: 0x0001FD78
				// (set) Token: 0x06000684 RID: 1668 RVA: 0x00021BA0 File Offset: 0x0001FDA0
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x17000179 RID: 377
				// (get) Token: 0x06000685 RID: 1669 RVA: 0x00021BC4 File Offset: 0x0001FDC4
				// (set) Token: 0x06000686 RID: 1670 RVA: 0x00021BF8 File Offset: 0x0001FDF8
				public unsafe global::Il2CppSystem.Object field_Private_Object_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Private_Object_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700017A RID: 378
				// (get) Token: 0x06000687 RID: 1671 RVA: 0x00021C20 File Offset: 0x0001FE20
				// (set) Token: 0x06000688 RID: 1672 RVA: 0x00021C54 File Offset: 0x0001FE54
				public unsafe ForieroEngineExtensions.FireCoroutine field_Public_FireCoroutine_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Public_FireCoroutine_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.FireCoroutine>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_field_Public_FireCoroutine_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700017B RID: 379
				// (get) Token: 0x06000689 RID: 1673 RVA: 0x00021C7C File Offset: 0x0001FE7C
				// (set) Token: 0x0600068A RID: 1674 RVA: 0x00021CA4 File Offset: 0x0001FEA4
				public unsafe int frameDelay
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_frameDelay);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_frameDelay)) = value;
					}
				}

				// Token: 0x1700017C RID: 380
				// (get) Token: 0x0600068B RID: 1675 RVA: 0x00021CC8 File Offset: 0x0001FEC8
				// (set) Token: 0x0600068C RID: 1676 RVA: 0x00021CFC File Offset: 0x0001FEFC
				public unsafe Action onFire
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_onFire);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.FireCoroutine._FireFrameDelay_d__9.NativeFieldInfoPtr_onFire), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040004A1 RID: 1185
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x040004A2 RID: 1186
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

				// Token: 0x040004A3 RID: 1187
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_FireCoroutine_0;

				// Token: 0x040004A4 RID: 1188
				private static readonly IntPtr NativeFieldInfoPtr_frameDelay;

				// Token: 0x040004A5 RID: 1189
				private static readonly IntPtr NativeFieldInfoPtr_onFire;

				// Token: 0x040004A6 RID: 1190
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x040004A7 RID: 1191
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x040004A8 RID: 1192
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x040004A9 RID: 1193
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x040004AA RID: 1194
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x040004AB RID: 1195
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}

		// Token: 0x020000BF RID: 191
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<PlayOneShotDelayed>d__14")]
		public sealed class _PlayOneShotDelayed_d__14 : global::Il2CppSystem.Object
		{
			// Token: 0x0600068D RID: 1677 RVA: 0x00021D24 File Offset: 0x0001FF24
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _PlayOneShotDelayed_d__14(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600068E RID: 1678 RVA: 0x00021D84 File Offset: 0x0001FF84
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600068F RID: 1679 RVA: 0x00021DC8 File Offset: 0x0001FFC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117052, XrefRangeEnd = 1117055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x06000690 RID: 1680 RVA: 0x00021E18 File Offset: 0x00020018
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000691 RID: 1681 RVA: 0x00021E70 File Offset: 0x00020070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117055, XrefRangeEnd = 1117061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x06000692 RID: 1682 RVA: 0x00021EB4 File Offset: 0x000200B4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000693 RID: 1683 RVA: 0x00021F0C File Offset: 0x0002010C
			// Note: this type is marked as 'beforefieldinit'.
			static _PlayOneShotDelayed_d__14()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<PlayOneShotDelayed>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr);
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, "<>1__state");
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, "<>2__current");
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_aDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, "aDelay");
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_anAudioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, "anAudioSource");
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_anAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, "anAudioClip");
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, 100664070);
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, 100664071);
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, 100664072);
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, 100664073);
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, 100664074);
				ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._PlayOneShotDelayed_d__14>.NativeClassPtr, 100664075);
			}

			// Token: 0x06000694 RID: 1684 RVA: 0x00004557 File Offset: 0x00002757
			public _PlayOneShotDelayed_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x06000695 RID: 1685 RVA: 0x00022014 File Offset: 0x00020214
			// (set) Token: 0x06000696 RID: 1686 RVA: 0x0002203C File Offset: 0x0002023C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x06000697 RID: 1687 RVA: 0x00022060 File Offset: 0x00020260
			// (set) Token: 0x06000698 RID: 1688 RVA: 0x00022094 File Offset: 0x00020294
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000699 RID: 1689 RVA: 0x000220BC File Offset: 0x000202BC
			// (set) Token: 0x0600069A RID: 1690 RVA: 0x000220E4 File Offset: 0x000202E4
			public unsafe float aDelay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_aDelay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_aDelay)) = value;
				}
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x0600069B RID: 1691 RVA: 0x00022108 File Offset: 0x00020308
			// (set) Token: 0x0600069C RID: 1692 RVA: 0x0002213C File Offset: 0x0002033C
			public unsafe AudioSource anAudioSource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_anAudioSource);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_anAudioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000183 RID: 387
			// (get) Token: 0x0600069D RID: 1693 RVA: 0x00022164 File Offset: 0x00020364
			// (set) Token: 0x0600069E RID: 1694 RVA: 0x00022198 File Offset: 0x00020398
			public unsafe AudioClip anAudioClip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_anAudioClip);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._PlayOneShotDelayed_d__14.NativeFieldInfoPtr_anAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004AC RID: 1196
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040004AD RID: 1197
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeFieldInfoPtr_aDelay;

			// Token: 0x040004AF RID: 1199
			private static readonly IntPtr NativeFieldInfoPtr_anAudioSource;

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeFieldInfoPtr_anAudioClip;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040004B5 RID: 1205
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004B6 RID: 1206
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020000C0 RID: 192
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<>c__DisplayClass30_0`2")]
		public sealed class __c__DisplayClass30_0<TKey, TValue> : global::Il2CppSystem.Object
		{
			// Token: 0x0600069F RID: 1695 RVA: 0x000221C0 File Offset: 0x000203C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass30_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006A0 RID: 1696 RVA: 0x0002220C File Offset: 0x0002040C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Shuffle_b__0(KeyValuePair<TKey, TValue> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeMethodInfoPtr__Shuffle_b__0_Internal_Int32_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006A1 RID: 1697 RVA: 0x00022274 File Offset: 0x00020474
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass30_0()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<>c__DisplayClass30_0`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>>.NativeClassPtr);
				ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeFieldInfoPtr_r = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>>.NativeClassPtr, "r");
				ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>>.NativeClassPtr, 100664076);
				ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeMethodInfoPtr__Shuffle_b__0_Internal_Int32_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>>.NativeClassPtr, 100664077);
			}

			// Token: 0x060006A2 RID: 1698 RVA: 0x00004557 File Offset: 0x00002757
			public __c__DisplayClass30_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00022328 File Offset: 0x00020528
			// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0002235C File Offset: 0x0002055C
			public unsafe global::Il2CppSystem.Random r
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeFieldInfoPtr_r);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Random>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions.__c__DisplayClass30_0<TKey, TValue>.NativeFieldInfoPtr_r), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeFieldInfoPtr_r;

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeMethodInfoPtr__Shuffle_b__0_Internal_Int32_KeyValuePair_2_TKey_TValue_0;
		}

		// Token: 0x020000C1 RID: 193
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<>c__30`2")]
		[Serializable]
		public sealed class __c__30<TKey, TValue> : global::Il2CppSystem.Object
		{
			// Token: 0x060006A5 RID: 1701 RVA: 0x00022384 File Offset: 0x00020584
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__30()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006A6 RID: 1702 RVA: 0x000223D0 File Offset: 0x000205D0
			[CallerCount(0)]
			public unsafe TKey _Shuffle_b__30_1(KeyValuePair<TKey, TValue> item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeMethodInfoPtr__Shuffle_b__30_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, false, true);
				}
			}

			// Token: 0x060006A7 RID: 1703 RVA: 0x00022434 File Offset: 0x00020634
			[CallerCount(0)]
			public unsafe TValue _Shuffle_b__30_2(KeyValuePair<TKey, TValue> item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeMethodInfoPtr__Shuffle_b__30_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
				}
			}

			// Token: 0x060006A8 RID: 1704 RVA: 0x00022498 File Offset: 0x00020698
			// Note: this type is marked as 'beforefieldinit'.
			static __c__30()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<>c__30`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr);
				ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr, "<>9");
				ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr, "<>9__30_1");
				ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr, "<>9__30_2");
				ForieroEngineExtensions.__c__30<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr, 100664079);
				ForieroEngineExtensions.__c__30<TKey, TValue>.NativeMethodInfoPtr__Shuffle_b__30_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr, 100664080);
				ForieroEngineExtensions.__c__30<TKey, TValue>.NativeMethodInfoPtr__Shuffle_b__30_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__30<TKey, TValue>>.NativeClassPtr, 100664081);
			}

			// Token: 0x060006A9 RID: 1705 RVA: 0x00004557 File Offset: 0x00002757
			public __c__30(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x060006AA RID: 1706 RVA: 0x00022588 File Offset: 0x00020788
			// (set) Token: 0x060006AB RID: 1707 RVA: 0x000225B3 File Offset: 0x000207B3
			public unsafe static ForieroEngineExtensions.__c__30<TKey, TValue> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.__c__30<TKey, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x060006AC RID: 1708 RVA: 0x000225C8 File Offset: 0x000207C8
			// (set) Token: 0x060006AD RID: 1709 RVA: 0x000225F3 File Offset: 0x000207F3
			public unsafe static Func<KeyValuePair<TKey, TValue>, TKey> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TKey>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x060006AE RID: 1710 RVA: 0x00022608 File Offset: 0x00020808
			// (set) Token: 0x060006AF RID: 1711 RVA: 0x00022633 File Offset: 0x00020833
			public unsafe static Func<KeyValuePair<TKey, TValue>, TValue> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__30<TKey, TValue>.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeMethodInfoPtr__Shuffle_b__30_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeMethodInfoPtr__Shuffle_b__30_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0;
		}

		// Token: 0x020000C2 RID: 194
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<>c__31`2")]
		[Serializable]
		public sealed class __c__31<TKey, TValue> : global::Il2CppSystem.Object
		{
			// Token: 0x060006B0 RID: 1712 RVA: 0x00022648 File Offset: 0x00020848
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__31()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006B1 RID: 1713 RVA: 0x00022694 File Offset: 0x00020894
			[CallerCount(0)]
			public unsafe TValue _SortByValue_b__31_0(KeyValuePair<TKey, TValue> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__SortByValue_b__31_0_Internal_TValue_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
				}
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x000226F8 File Offset: 0x000208F8
			[CallerCount(0)]
			public unsafe TKey _SortByValue_b__31_1(KeyValuePair<TKey, TValue> item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__SortByValue_b__31_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, false, true);
				}
			}

			// Token: 0x060006B3 RID: 1715 RVA: 0x0002275C File Offset: 0x0002095C
			[CallerCount(0)]
			public unsafe TValue _SortByValue_b__31_2(KeyValuePair<TKey, TValue> item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__SortByValue_b__31_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
				}
			}

			// Token: 0x060006B4 RID: 1716 RVA: 0x000227C0 File Offset: 0x000209C0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__31()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<>c__31`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr);
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, "<>9");
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, "<>9__31_0");
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, "<>9__31_1");
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, "<>9__31_2");
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, 100664083);
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__SortByValue_b__31_0_Internal_TValue_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, 100664084);
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__SortByValue_b__31_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, 100664085);
				ForieroEngineExtensions.__c__31<TKey, TValue>.NativeMethodInfoPtr__SortByValue_b__31_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__31<TKey, TValue>>.NativeClassPtr, 100664086);
			}

			// Token: 0x060006B5 RID: 1717 RVA: 0x00004557 File Offset: 0x00002757
			public __c__31(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000228D8 File Offset: 0x00020AD8
			// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00022903 File Offset: 0x00020B03
			public unsafe static ForieroEngineExtensions.__c__31<TKey, TValue> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.__c__31<TKey, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00022918 File Offset: 0x00020B18
			// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00022943 File Offset: 0x00020B43
			public unsafe static Func<KeyValuePair<TKey, TValue>, TValue> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x060006BA RID: 1722 RVA: 0x00022958 File Offset: 0x00020B58
			// (set) Token: 0x060006BB RID: 1723 RVA: 0x00022983 File Offset: 0x00020B83
			public unsafe static Func<KeyValuePair<TKey, TValue>, TKey> __9__31_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TKey>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x060006BC RID: 1724 RVA: 0x00022998 File Offset: 0x00020B98
			// (set) Token: 0x060006BD RID: 1725 RVA: 0x000229C3 File Offset: 0x00020BC3
			public unsafe static Func<KeyValuePair<TKey, TValue>, TValue> __9__31_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__31<TKey, TValue>.NativeFieldInfoPtr___9__31_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeFieldInfoPtr___9__31_1;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeFieldInfoPtr___9__31_2;

			// Token: 0x040004C4 RID: 1220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004C5 RID: 1221
			private static readonly IntPtr NativeMethodInfoPtr__SortByValue_b__31_0_Internal_TValue_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040004C6 RID: 1222
			private static readonly IntPtr NativeMethodInfoPtr__SortByValue_b__31_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040004C7 RID: 1223
			private static readonly IntPtr NativeMethodInfoPtr__SortByValue_b__31_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0;
		}

		// Token: 0x020000C3 RID: 195
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<>c__32`2")]
		[Serializable]
		public sealed class __c__32<TKey, TValue> : global::Il2CppSystem.Object
		{
			// Token: 0x060006BE RID: 1726 RVA: 0x000229D8 File Offset: 0x00020BD8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006BF RID: 1727 RVA: 0x00022A24 File Offset: 0x00020C24
			[CallerCount(0)]
			public unsafe TKey _SortByKey_b__32_0(KeyValuePair<TKey, TValue> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__SortByKey_b__32_0_Internal_TKey_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, false, true);
				}
			}

			// Token: 0x060006C0 RID: 1728 RVA: 0x00022A88 File Offset: 0x00020C88
			[CallerCount(0)]
			public unsafe TKey _SortByKey_b__32_1(KeyValuePair<TKey, TValue> item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__SortByKey_b__32_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr, false, true);
				}
			}

			// Token: 0x060006C1 RID: 1729 RVA: 0x00022AEC File Offset: 0x00020CEC
			[CallerCount(0)]
			public unsafe TValue _SortByKey_b__32_2(KeyValuePair<TKey, TValue> item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__SortByKey_b__32_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TValue>(intPtr, false, true);
				}
			}

			// Token: 0x060006C2 RID: 1730 RVA: 0x00022B50 File Offset: 0x00020D50
			// Note: this type is marked as 'beforefieldinit'.
			static __c__32()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<>c__32`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr);
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, "<>9");
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, "<>9__32_0");
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, "<>9__32_1");
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, "<>9__32_2");
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, 100664088);
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__SortByKey_b__32_0_Internal_TKey_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, 100664089);
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__SortByKey_b__32_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, 100664090);
				ForieroEngineExtensions.__c__32<TKey, TValue>.NativeMethodInfoPtr__SortByKey_b__32_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__32<TKey, TValue>>.NativeClassPtr, 100664091);
			}

			// Token: 0x060006C3 RID: 1731 RVA: 0x00004557 File Offset: 0x00002757
			public __c__32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00022C68 File Offset: 0x00020E68
			// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00022C93 File Offset: 0x00020E93
			public unsafe static ForieroEngineExtensions.__c__32<TKey, TValue> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.__c__32<TKey, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00022CA8 File Offset: 0x00020EA8
			// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00022CD3 File Offset: 0x00020ED3
			public unsafe static Func<KeyValuePair<TKey, TValue>, TKey> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TKey>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000190 RID: 400
			// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00022CE8 File Offset: 0x00020EE8
			// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00022D13 File Offset: 0x00020F13
			public unsafe static Func<KeyValuePair<TKey, TValue>, TKey> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TKey>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000191 RID: 401
			// (get) Token: 0x060006CA RID: 1738 RVA: 0x00022D28 File Offset: 0x00020F28
			// (set) Token: 0x060006CB RID: 1739 RVA: 0x00022D53 File Offset: 0x00020F53
			public unsafe static Func<KeyValuePair<TKey, TValue>, TValue> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__32<TKey, TValue>.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004C8 RID: 1224
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004C9 RID: 1225
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x040004CA RID: 1226
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x040004CB RID: 1227
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x040004CC RID: 1228
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004CD RID: 1229
			private static readonly IntPtr NativeMethodInfoPtr__SortByKey_b__32_0_Internal_TKey_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040004CE RID: 1230
			private static readonly IntPtr NativeMethodInfoPtr__SortByKey_b__32_1_Internal_TKey_KeyValuePair_2_TKey_TValue_0;

			// Token: 0x040004CF RID: 1231
			private static readonly IntPtr NativeMethodInfoPtr__SortByKey_b__32_2_Internal_TValue_KeyValuePair_2_TKey_TValue_0;
		}

		// Token: 0x020000C4 RID: 196
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<TakeOrDefault>d__74`1")]
		public sealed class _TakeOrDefault_d__74<T> : global::Il2CppSystem.Object
		{
			// Token: 0x060006CC RID: 1740 RVA: 0x00022D68 File Offset: 0x00020F68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TakeOrDefault_d__74(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006CD RID: 1741 RVA: 0x00022DC8 File Offset: 0x00020FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006CE RID: 1742 RVA: 0x00022E0C File Offset: 0x0002100C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117061, XrefRangeEnd = 1117078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060006CF RID: 1743 RVA: 0x00022E5C File Offset: 0x0002105C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117078, XrefRangeEnd = 1117081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00022EA0 File Offset: 0x000210A0
			public unsafe T System.Collections.Generic.IEnumerator<T>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x00022EF0 File Offset: 0x000210F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117081, XrefRangeEnd = 1117087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700019C RID: 412
			// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00022F34 File Offset: 0x00021134
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x00022F8C File Offset: 0x0002118C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1117087, XrefRangeEnd = 1117092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
			}

			// Token: 0x060006D4 RID: 1748 RVA: 0x00022FE4 File Offset: 0x000211E4
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060006D5 RID: 1749 RVA: 0x0002303C File Offset: 0x0002123C
			// Note: this type is marked as 'beforefieldinit'.
			static _TakeOrDefault_d__74()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<TakeOrDefault>d__74`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<>1__state");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<>2__current");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<>l__initialThreadId");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_enumerable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "enumerable");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___3__enumerable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<>3__enumerable");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "length");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___3__length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<>3__length");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr__count_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<count>5__2");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, "<>7__wrap2");
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664092);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664093);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664094);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664095);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664096);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664097);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664098);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664099);
				ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions._TakeOrDefault_d__74<T>>.NativeClassPtr, 100664100);
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x00004557 File Offset: 0x00002757
			public _TakeOrDefault_d__74(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000192 RID: 402
			// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0002320C File Offset: 0x0002140C
			// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00023234 File Offset: 0x00021434
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000193 RID: 403
			// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00023258 File Offset: 0x00021458
			// (set) Token: 0x060006DA RID: 1754 RVA: 0x00023284 File Offset: 0x00021484
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_T_0);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17000194 RID: 404
			// (get) Token: 0x060006DB RID: 1755 RVA: 0x00023340 File Offset: 0x00021540
			// (set) Token: 0x060006DC RID: 1756 RVA: 0x00023368 File Offset: 0x00021568
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000195 RID: 405
			// (get) Token: 0x060006DD RID: 1757 RVA: 0x0002338C File Offset: 0x0002158C
			// (set) Token: 0x060006DE RID: 1758 RVA: 0x000233C0 File Offset: 0x000215C0
			public unsafe IEnumerable<T> enumerable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_enumerable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_enumerable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000196 RID: 406
			// (get) Token: 0x060006DF RID: 1759 RVA: 0x000233E8 File Offset: 0x000215E8
			// (set) Token: 0x060006E0 RID: 1760 RVA: 0x0002341C File Offset: 0x0002161C
			public unsafe IEnumerable<T> __3__enumerable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___3__enumerable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___3__enumerable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00023444 File Offset: 0x00021644
			// (set) Token: 0x060006E2 RID: 1762 RVA: 0x0002346C File Offset: 0x0002166C
			public unsafe int length
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_length);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr_length)) = value;
				}
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00023490 File Offset: 0x00021690
			// (set) Token: 0x060006E4 RID: 1764 RVA: 0x000234B8 File Offset: 0x000216B8
			public unsafe int __3__length
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___3__length);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___3__length)) = value;
				}
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x060006E5 RID: 1765 RVA: 0x000234DC File Offset: 0x000216DC
			// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00023504 File Offset: 0x00021704
			public unsafe int _count_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr__count_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr__count_5__2)) = value;
				}
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00023528 File Offset: 0x00021728
			// (set) Token: 0x060006E8 RID: 1768 RVA: 0x0002355C File Offset: 0x0002175C
			public unsafe IEnumerator<T> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForieroEngineExtensions._TakeOrDefault_d__74<T>.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004D0 RID: 1232
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040004D1 RID: 1233
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040004D3 RID: 1235
			private static readonly IntPtr NativeFieldInfoPtr_enumerable;

			// Token: 0x040004D4 RID: 1236
			private static readonly IntPtr NativeFieldInfoPtr___3__enumerable;

			// Token: 0x040004D5 RID: 1237
			private static readonly IntPtr NativeFieldInfoPtr_length;

			// Token: 0x040004D6 RID: 1238
			private static readonly IntPtr NativeFieldInfoPtr___3__length;

			// Token: 0x040004D7 RID: 1239
			private static readonly IntPtr NativeFieldInfoPtr__count_5__2;

			// Token: 0x040004D8 RID: 1240
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040004D9 RID: 1241
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040004DA RID: 1242
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004DB RID: 1243
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040004DC RID: 1244
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040004DD RID: 1245
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0;

			// Token: 0x040004DE RID: 1246
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004DF RID: 1247
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040004E0 RID: 1248
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

			// Token: 0x040004E1 RID: 1249
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020000C5 RID: 197
		[ObfuscatedName("ForieroEngine.Extensions.ForieroEngineExtensions/<>c__77`1")]
		[Serializable]
		public sealed class __c__77<T> : global::Il2CppSystem.Object
		{
			// Token: 0x060006E9 RID: 1769 RVA: 0x00023584 File Offset: 0x00021784
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__77()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__77<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x000235D0 File Offset: 0x000217D0
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RandomOrDefault_b__77_0(T element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = element;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref element;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ForieroEngineExtensions.__c__77<T>.NativeMethodInfoPtr__RandomOrDefault_b__77_0_Internal_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00023678 File Offset: 0x00021878
			// Note: this type is marked as 'beforefieldinit'.
			static __c__77()
			{
				Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr, "<>c__77`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr);
				ForieroEngineExtensions.__c__77<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr, "<>9");
				ForieroEngineExtensions.__c__77<T>.NativeFieldInfoPtr___9__77_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr, "<>9__77_0");
				ForieroEngineExtensions.__c__77<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr, 100664102);
				ForieroEngineExtensions.__c__77<T>.NativeMethodInfoPtr__RandomOrDefault_b__77_0_Internal_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForieroEngineExtensions.__c__77<T>>.NativeClassPtr, 100664103);
			}

			// Token: 0x060006EC RID: 1772 RVA: 0x00004557 File Offset: 0x00002757
			public __c__77(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019D RID: 413
			// (get) Token: 0x060006ED RID: 1773 RVA: 0x00023730 File Offset: 0x00021930
			// (set) Token: 0x060006EE RID: 1774 RVA: 0x0002375B File Offset: 0x0002195B
			public unsafe static ForieroEngineExtensions.__c__77<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__77<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForieroEngineExtensions.__c__77<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__77<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x060006EF RID: 1775 RVA: 0x00023770 File Offset: 0x00021970
			// (set) Token: 0x060006F0 RID: 1776 RVA: 0x0002379B File Offset: 0x0002199B
			public unsafe static Func<T, bool> __9__77_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ForieroEngineExtensions.__c__77<T>.NativeFieldInfoPtr___9__77_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForieroEngineExtensions.__c__77<T>.NativeFieldInfoPtr___9__77_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004E2 RID: 1250
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004E3 RID: 1251
			private static readonly IntPtr NativeFieldInfoPtr___9__77_0;

			// Token: 0x040004E4 RID: 1252
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004E5 RID: 1253
			private static readonly IntPtr NativeMethodInfoPtr__RandomOrDefault_b__77_0_Internal_Boolean_T_0;
		}

		// Token: 0x020000C6 RID: 198
		private sealed class MethodInfoStoreGeneric_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>
		{
			// Token: 0x040004E6 RID: 1254
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C7 RID: 199
		private sealed class MethodInfoStoreGeneric_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>
		{
			// Token: 0x040004E7 RID: 1255
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C8 RID: 200
		private sealed class MethodInfoStoreGeneric_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0<T>
		{
			// Token: 0x040004E8 RID: 1256
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Populate_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C9 RID: 201
		private sealed class MethodInfoStoreGeneric_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0<T>
		{
			// Token: 0x040004E9 RID: 1257
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_PopulateNullValues_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CA RID: 202
		private sealed class MethodInfoStoreGeneric_AddLast_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>
		{
			// Token: 0x040004EA RID: 1258
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_AddLast_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CB RID: 203
		private sealed class MethodInfoStoreGeneric_AddFirst_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0<T>
		{
			// Token: 0x040004EB RID: 1259
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_AddFirst_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CC RID: 204
		private sealed class MethodInfoStoreGeneric_Log_Public_Static_Void_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x040004EC RID: 1260
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Log_Public_Static_Void_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CD RID: 205
		private sealed class MethodInfoStoreGeneric_LogWarning_Public_Static_Void_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x040004ED RID: 1261
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_LogWarning_Public_Static_Void_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CE RID: 206
		private sealed class MethodInfoStoreGeneric_LogError_Public_Static_Void_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x040004EE RID: 1262
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_LogError_Public_Static_Void_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CF RID: 207
		private sealed class MethodInfoStoreGeneric_Slice_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_Int32_0<T>
		{
			// Token: 0x040004EF RID: 1263
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Slice_Public_Static_Il2CppArrayBase_1_T_Il2CppArrayBase_1_T_Int32_Int32_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D0 RID: 208
		private sealed class MethodInfoStoreGeneric_Random_Public_Static_T_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x040004F0 RID: 1264
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Random_Public_Static_T_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D1 RID: 209
		private sealed class MethodInfoStoreGeneric_IndexInRange_Public_Static_Boolean_IList_1_T_Int32_0<T>
		{
			// Token: 0x040004F1 RID: 1265
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_IndexInRange_Public_Static_Boolean_IList_1_T_Int32_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D2 RID: 210
		private sealed class MethodInfoStoreGeneric_Shuffle_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0<TKey, TValue>
		{
			// Token: 0x040004F2 RID: 1266
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Shuffle_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x020000D3 RID: 211
		private sealed class MethodInfoStoreGeneric_SortByValue_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0<TKey, TValue>
		{
			// Token: 0x040004F3 RID: 1267
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_SortByValue_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x020000D4 RID: 212
		private sealed class MethodInfoStoreGeneric_SortByKey_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0<TKey, TValue>
		{
			// Token: 0x040004F4 RID: 1268
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_SortByKey_Public_Static_Dictionary_2_TKey_TValue_Dictionary_2_TKey_TValue_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x020000D5 RID: 213
		private sealed class MethodInfoStoreGeneric_Shuffle_Public_Static_Void_IList_1_T_0<T>
		{
			// Token: 0x040004F5 RID: 1269
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_Shuffle_Public_Static_Void_IList_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D6 RID: 214
		private sealed class MethodInfoStoreGeneric_PeekOrDefault_Public_Static_T_Queue_1_T_0<T>
		{
			// Token: 0x040004F6 RID: 1270
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_PeekOrDefault_Public_Static_T_Queue_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D7 RID: 215
		private sealed class MethodInfoStoreGeneric_ToStringCached_Public_Static_String_T_0<T>
		{
			// Token: 0x040004F7 RID: 1271
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_ToStringCached_Public_Static_String_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D8 RID: 216
		private sealed class MethodInfoStoreGeneric_GetInterfaceComponent_Public_Static_I_GameObject_0<I>
		{
			// Token: 0x040004F8 RID: 1272
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_GetInterfaceComponent_Public_Static_I_GameObject_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<I>.NativeClassPtr)) }))));
		}

		// Token: 0x020000D9 RID: 217
		private sealed class MethodInfoStoreGeneric_FindObjectsOfInterface_Public_Static_List_1_I_GameObject_0<I>
		{
			// Token: 0x040004F9 RID: 1273
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_FindObjectsOfInterface_Public_Static_List_1_I_GameObject_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<I>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DA RID: 218
		private sealed class MethodInfoStoreGeneric_AddOrGetComponent_Public_Static_T_GameObject_0<T>
		{
			// Token: 0x040004FA RID: 1274
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_AddOrGetComponent_Public_Static_T_GameObject_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DB RID: 219
		private sealed class MethodInfoStoreGeneric_GetComponentUltimate_Public_Static_T_GameObject_0<T>
		{
			// Token: 0x040004FB RID: 1275
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_GetComponentUltimate_Public_Static_T_GameObject_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DC RID: 220
		private sealed class MethodInfoStoreGeneric_GetComponentsUltimate_Public_Static_Il2CppArrayBase_1_T_GameObject_0<T>
		{
			// Token: 0x040004FC RID: 1276
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_GetComponentsUltimate_Public_Static_Il2CppArrayBase_1_T_GameObject_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DD RID: 221
		private sealed class MethodInfoStoreGeneric_GetSafeComponent_Public_Static_T_GameObject_0<T>
		{
			// Token: 0x040004FD RID: 1277
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_GetSafeComponent_Public_Static_T_GameObject_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DE RID: 222
		private sealed class MethodInfoStoreGeneric_TakeOrDefault_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Int32_0<T>
		{
			// Token: 0x040004FE RID: 1278
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_TakeOrDefault_Public_Static_IEnumerable_1_T_IEnumerable_1_T_Int32_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DF RID: 223
		private sealed class MethodInfoStoreGeneric_RandomOrDefault_Public_Static_T_IEnumerable_1_T_Func_2_T_Boolean_0<T>
		{
			// Token: 0x040004FF RID: 1279
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_RandomOrDefault_Public_Static_T_IEnumerable_1_T_Func_2_T_Boolean_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E0 RID: 224
		private sealed class MethodInfoStoreGeneric_RandomOrDefault_Public_Static_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000500 RID: 1280
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_RandomOrDefault_Public_Static_T_IEnumerable_1_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E1 RID: 225
		private sealed class MethodInfoStoreGeneric_CloneBinaryFormater_Public_Static_T_T_0<T>
		{
			// Token: 0x04000501 RID: 1281
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_CloneBinaryFormater_Public_Static_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E2 RID: 226
		private sealed class MethodInfoStoreGeneric_CloneNewtonsoftJson_Public_Static_T_T_0<T>
		{
			// Token: 0x04000502 RID: 1282
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_CloneNewtonsoftJson_Public_Static_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E3 RID: 227
		private sealed class MethodInfoStoreGeneric_CloneUnityJson_Public_Static_T_T_0<T>
		{
			// Token: 0x04000503 RID: 1283
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ForieroEngineExtensions.NativeMethodInfoPtr_CloneUnityJson_Public_Static_T_T_0, Il2CppClassPointerStore<ForieroEngineExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
