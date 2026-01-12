using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Playables
{
	// Token: 0x0200092C RID: 2348
	public static class PlayableExtensions : Object
	{
		// Token: 0x06003248 RID: 12872 RVA: 0x000A2FFC File Offset: 0x000A11FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 845404, RefRangeEnd = 845406, XrefRangeStart = 845396, XrefRangeEnd = 845404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_IsValid_Public_Static_Boolean_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x000A3094 File Offset: 0x000A1294
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845414, RefRangeEnd = 845415, XrefRangeStart = 845406, XrefRangeEnd = 845414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayState GetPlayState<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetPlayState_Public_Static_PlayState_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x000A312C File Offset: 0x000A132C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845423, RefRangeEnd = 845424, XrefRangeStart = 845415, XrefRangeEnd = 845423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Play<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_Play_Public_Static_Void_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x000A31B4 File Offset: 0x000A13B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 845432, RefRangeEnd = 845437, XrefRangeStart = 845424, XrefRangeEnd = 845432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Pause<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_Pause_Public_Static_Void_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000A323C File Offset: 0x000A143C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845445, RefRangeEnd = 845446, XrefRangeStart = 845437, XrefRangeEnd = 845445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSpeed<U>(this U playable, double value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetSpeed_Public_Static_Void_U_Double_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x000A32D8 File Offset: 0x000A14D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 845454, RefRangeEnd = 845456, XrefRangeStart = 845446, XrefRangeEnd = 845454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDuration<U>(this U playable, double value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetDuration_Public_Static_Void_U_Double_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x000A3374 File Offset: 0x000A1574
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 845464, RefRangeEnd = 845471, XrefRangeStart = 845456, XrefRangeEnd = 845464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetDuration<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetDuration_Public_Static_Double_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x000A340C File Offset: 0x000A160C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 845479, RefRangeEnd = 845487, XrefRangeStart = 845471, XrefRangeEnd = 845479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTime<U>(this U playable, double value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetTime_Public_Static_Void_U_Double_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x000A34A8 File Offset: 0x000A16A8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 845495, RefRangeEnd = 845501, XrefRangeStart = 845487, XrefRangeEnd = 845495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetTime<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetTime_Public_Static_Double_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x000A3540 File Offset: 0x000A1740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845509, RefRangeEnd = 845510, XrefRangeStart = 845501, XrefRangeEnd = 845509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDone<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_IsDone_Public_Static_Boolean_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06003252 RID: 12882 RVA: 0x000A35D8 File Offset: 0x000A17D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 845518, RefRangeEnd = 845520, XrefRangeStart = 845510, XrefRangeEnd = 845518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPropagateSetTime<U>(this U playable, bool value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetPropagateSetTime_Public_Static_Void_U_Boolean_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003253 RID: 12883 RVA: 0x000A3674 File Offset: 0x000A1874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845528, RefRangeEnd = 845529, XrefRangeStart = 845520, XrefRangeEnd = 845528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInputCount<U>(this U playable, int value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetInputCount_Public_Static_Void_U_Int32_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003254 RID: 12884 RVA: 0x000A3710 File Offset: 0x000A1910
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 845537, RefRangeEnd = 845545, XrefRangeStart = 845529, XrefRangeEnd = 845537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetInputCount<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetInputCount_Public_Static_Int32_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x000A37A8 File Offset: 0x000A19A8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 845553, RefRangeEnd = 845558, XrefRangeStart = 845545, XrefRangeEnd = 845553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Playable GetInput<U>(this U playable, int inputPort) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputPort;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetInput_Public_Static_Playable_U_Int32_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x000A3854 File Offset: 0x000A1A54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845566, RefRangeEnd = 845567, XrefRangeStart = 845558, XrefRangeEnd = 845566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInputWeight<U>(this U playable, int inputIndex, float weight) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetInputWeight_Public_Static_Void_U_Int32_Single_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000A3904 File Offset: 0x000A1B04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845579, RefRangeEnd = 845580, XrefRangeStart = 845567, XrefRangeEnd = 845579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInputWeight<U, V>(this U playable, V input, float weight) where U : new() where V : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(V).IsValueType)
			{
				V v = input;
				intPtr2 = ((v is string) ? IL2CPP.ManagedStringToIl2Cpp(v as string) : IL2CPP.Il2CppObjectBaseToPtr(v as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref input;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetInputWeight_Public_Static_Void_U_V_Single_0<U, V>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x000A39F8 File Offset: 0x000A1BF8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 845588, RefRangeEnd = 845593, XrefRangeStart = 845580, XrefRangeEnd = 845588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetInputWeight<U>(this U playable, int inputIndex) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputIndex;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetInputWeight_Public_Static_Single_U_Int32_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x000A3AA4 File Offset: 0x000A1CA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845601, RefRangeEnd = 845602, XrefRangeStart = 845593, XrefRangeEnd = 845601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTraversalMode<U>(this U playable, PlayableTraversalMode mode) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetTraversalMode_Public_Static_Void_U_PlayableTraversalMode_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600325A RID: 12890 RVA: 0x000A3B40 File Offset: 0x000A1D40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 845610, RefRangeEnd = 845612, XrefRangeStart = 845602, XrefRangeEnd = 845610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DirectorWrapMode GetTimeWrapMode<U>(this U playable) where U : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_GetTimeWrapMode_Internal_Static_DirectorWrapMode_U_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600325B RID: 12891 RVA: 0x000A3BD8 File Offset: 0x000A1DD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845620, RefRangeEnd = 845621, XrefRangeStart = 845612, XrefRangeEnd = 845620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTimeWrapMode<U>(this U playable, DirectorWrapMode value) where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = playable;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref playable;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayableExtensions.MethodInfoStoreGeneric_SetTimeWrapMode_Internal_Static_Void_U_DirectorWrapMode_0<U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x000A3C74 File Offset: 0x000A1E74
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableExtensions()
		{
			Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "PlayableExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr);
			PlayableExtensions.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667027);
			PlayableExtensions.NativeMethodInfoPtr_GetPlayState_Public_Static_PlayState_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667028);
			PlayableExtensions.NativeMethodInfoPtr_Play_Public_Static_Void_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667029);
			PlayableExtensions.NativeMethodInfoPtr_Pause_Public_Static_Void_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667030);
			PlayableExtensions.NativeMethodInfoPtr_SetSpeed_Public_Static_Void_U_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667031);
			PlayableExtensions.NativeMethodInfoPtr_SetDuration_Public_Static_Void_U_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667032);
			PlayableExtensions.NativeMethodInfoPtr_GetDuration_Public_Static_Double_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667033);
			PlayableExtensions.NativeMethodInfoPtr_SetTime_Public_Static_Void_U_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667034);
			PlayableExtensions.NativeMethodInfoPtr_GetTime_Public_Static_Double_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667035);
			PlayableExtensions.NativeMethodInfoPtr_IsDone_Public_Static_Boolean_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667036);
			PlayableExtensions.NativeMethodInfoPtr_SetPropagateSetTime_Public_Static_Void_U_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667037);
			PlayableExtensions.NativeMethodInfoPtr_SetInputCount_Public_Static_Void_U_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667038);
			PlayableExtensions.NativeMethodInfoPtr_GetInputCount_Public_Static_Int32_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667039);
			PlayableExtensions.NativeMethodInfoPtr_GetInput_Public_Static_Playable_U_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667040);
			PlayableExtensions.NativeMethodInfoPtr_SetInputWeight_Public_Static_Void_U_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667041);
			PlayableExtensions.NativeMethodInfoPtr_SetInputWeight_Public_Static_Void_U_V_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667042);
			PlayableExtensions.NativeMethodInfoPtr_GetInputWeight_Public_Static_Single_U_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667043);
			PlayableExtensions.NativeMethodInfoPtr_SetTraversalMode_Public_Static_Void_U_PlayableTraversalMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667044);
			PlayableExtensions.NativeMethodInfoPtr_GetTimeWrapMode_Internal_Static_DirectorWrapMode_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667045);
			PlayableExtensions.NativeMethodInfoPtr_SetTimeWrapMode_Internal_Static_Void_U_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr, 100667046);
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PlayableExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001FF9 RID: 8185
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_U_0;

		// Token: 0x04001FFA RID: 8186
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayState_Public_Static_PlayState_U_0;

		// Token: 0x04001FFB RID: 8187
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Static_Void_U_0;

		// Token: 0x04001FFC RID: 8188
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Static_Void_U_0;

		// Token: 0x04001FFD RID: 8189
		private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Public_Static_Void_U_Double_0;

		// Token: 0x04001FFE RID: 8190
		private static readonly IntPtr NativeMethodInfoPtr_SetDuration_Public_Static_Void_U_Double_0;

		// Token: 0x04001FFF RID: 8191
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Static_Double_U_0;

		// Token: 0x04002000 RID: 8192
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Public_Static_Void_U_Double_0;

		// Token: 0x04002001 RID: 8193
		private static readonly IntPtr NativeMethodInfoPtr_GetTime_Public_Static_Double_U_0;

		// Token: 0x04002002 RID: 8194
		private static readonly IntPtr NativeMethodInfoPtr_IsDone_Public_Static_Boolean_U_0;

		// Token: 0x04002003 RID: 8195
		private static readonly IntPtr NativeMethodInfoPtr_SetPropagateSetTime_Public_Static_Void_U_Boolean_0;

		// Token: 0x04002004 RID: 8196
		private static readonly IntPtr NativeMethodInfoPtr_SetInputCount_Public_Static_Void_U_Int32_0;

		// Token: 0x04002005 RID: 8197
		private static readonly IntPtr NativeMethodInfoPtr_GetInputCount_Public_Static_Int32_U_0;

		// Token: 0x04002006 RID: 8198
		private static readonly IntPtr NativeMethodInfoPtr_GetInput_Public_Static_Playable_U_Int32_0;

		// Token: 0x04002007 RID: 8199
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeight_Public_Static_Void_U_Int32_Single_0;

		// Token: 0x04002008 RID: 8200
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeight_Public_Static_Void_U_V_Single_0;

		// Token: 0x04002009 RID: 8201
		private static readonly IntPtr NativeMethodInfoPtr_GetInputWeight_Public_Static_Single_U_Int32_0;

		// Token: 0x0400200A RID: 8202
		private static readonly IntPtr NativeMethodInfoPtr_SetTraversalMode_Public_Static_Void_U_PlayableTraversalMode_0;

		// Token: 0x0400200B RID: 8203
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeWrapMode_Internal_Static_DirectorWrapMode_U_0;

		// Token: 0x0400200C RID: 8204
		private static readonly IntPtr NativeMethodInfoPtr_SetTimeWrapMode_Internal_Static_Void_U_DirectorWrapMode_0;

		// Token: 0x0200092D RID: 2349
		private sealed class MethodInfoStoreGeneric_IsValid_Public_Static_Boolean_U_0<U>
		{
			// Token: 0x0400200D RID: 8205
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200092E RID: 2350
		private sealed class MethodInfoStoreGeneric_GetPlayState_Public_Static_PlayState_U_0<U>
		{
			// Token: 0x0400200E RID: 8206
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetPlayState_Public_Static_PlayState_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200092F RID: 2351
		private sealed class MethodInfoStoreGeneric_Play_Public_Static_Void_U_0<U>
		{
			// Token: 0x0400200F RID: 8207
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_Play_Public_Static_Void_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000930 RID: 2352
		private sealed class MethodInfoStoreGeneric_Pause_Public_Static_Void_U_0<U>
		{
			// Token: 0x04002010 RID: 8208
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_Pause_Public_Static_Void_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000931 RID: 2353
		private sealed class MethodInfoStoreGeneric_SetSpeed_Public_Static_Void_U_Double_0<U>
		{
			// Token: 0x04002011 RID: 8209
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetSpeed_Public_Static_Void_U_Double_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000932 RID: 2354
		private sealed class MethodInfoStoreGeneric_SetDuration_Public_Static_Void_U_Double_0<U>
		{
			// Token: 0x04002012 RID: 8210
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetDuration_Public_Static_Void_U_Double_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000933 RID: 2355
		private sealed class MethodInfoStoreGeneric_GetDuration_Public_Static_Double_U_0<U>
		{
			// Token: 0x04002013 RID: 8211
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetDuration_Public_Static_Double_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000934 RID: 2356
		private sealed class MethodInfoStoreGeneric_SetTime_Public_Static_Void_U_Double_0<U>
		{
			// Token: 0x04002014 RID: 8212
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetTime_Public_Static_Void_U_Double_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000935 RID: 2357
		private sealed class MethodInfoStoreGeneric_GetTime_Public_Static_Double_U_0<U>
		{
			// Token: 0x04002015 RID: 8213
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetTime_Public_Static_Double_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000936 RID: 2358
		private sealed class MethodInfoStoreGeneric_IsDone_Public_Static_Boolean_U_0<U>
		{
			// Token: 0x04002016 RID: 8214
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_IsDone_Public_Static_Boolean_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000937 RID: 2359
		private sealed class MethodInfoStoreGeneric_SetPropagateSetTime_Public_Static_Void_U_Boolean_0<U>
		{
			// Token: 0x04002017 RID: 8215
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetPropagateSetTime_Public_Static_Void_U_Boolean_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000938 RID: 2360
		private sealed class MethodInfoStoreGeneric_SetInputCount_Public_Static_Void_U_Int32_0<U>
		{
			// Token: 0x04002018 RID: 8216
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetInputCount_Public_Static_Void_U_Int32_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000939 RID: 2361
		private sealed class MethodInfoStoreGeneric_GetInputCount_Public_Static_Int32_U_0<U>
		{
			// Token: 0x04002019 RID: 8217
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetInputCount_Public_Static_Int32_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200093A RID: 2362
		private sealed class MethodInfoStoreGeneric_GetInput_Public_Static_Playable_U_Int32_0<U>
		{
			// Token: 0x0400201A RID: 8218
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetInput_Public_Static_Playable_U_Int32_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200093B RID: 2363
		private sealed class MethodInfoStoreGeneric_SetInputWeight_Public_Static_Void_U_Int32_Single_0<U>
		{
			// Token: 0x0400201B RID: 8219
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetInputWeight_Public_Static_Void_U_Int32_Single_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200093C RID: 2364
		private sealed class MethodInfoStoreGeneric_SetInputWeight_Public_Static_Void_U_V_Single_0<U, V>
		{
			// Token: 0x0400201C RID: 8220
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetInputWeight_Public_Static_Void_U_V_Single_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200093D RID: 2365
		private sealed class MethodInfoStoreGeneric_GetInputWeight_Public_Static_Single_U_Int32_0<U>
		{
			// Token: 0x0400201D RID: 8221
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetInputWeight_Public_Static_Single_U_Int32_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200093E RID: 2366
		private sealed class MethodInfoStoreGeneric_SetTraversalMode_Public_Static_Void_U_PlayableTraversalMode_0<U>
		{
			// Token: 0x0400201E RID: 8222
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetTraversalMode_Public_Static_Void_U_PlayableTraversalMode_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x0200093F RID: 2367
		private sealed class MethodInfoStoreGeneric_GetTimeWrapMode_Internal_Static_DirectorWrapMode_U_0<U>
		{
			// Token: 0x0400201F RID: 8223
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_GetTimeWrapMode_Internal_Static_DirectorWrapMode_U_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}

		// Token: 0x02000940 RID: 2368
		private sealed class MethodInfoStoreGeneric_SetTimeWrapMode_Internal_Static_Void_U_DirectorWrapMode_0<U>
		{
			// Token: 0x04002020 RID: 8224
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableExtensions.NativeMethodInfoPtr_SetTimeWrapMode_Internal_Static_Void_U_DirectorWrapMode_0, Il2CppClassPointerStore<PlayableExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}
	}
}
