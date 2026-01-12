using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000217 RID: 535
	public static class ScalableBufferManager : Object
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00023288 File Offset: 0x00021488
		public unsafe static float widthScaleFactor
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 762933, RefRangeEnd = 762942, XrefRangeStart = 762931, XrefRangeEnd = 762933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScalableBufferManager.NativeMethodInfoPtr_get_widthScaleFactor_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x000232CC File Offset: 0x000214CC
		public unsafe static float heightScaleFactor
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 762944, RefRangeEnd = 762953, XrefRangeStart = 762942, XrefRangeEnd = 762944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScalableBufferManager.NativeMethodInfoPtr_get_heightScaleFactor_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00023310 File Offset: 0x00021510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762953, XrefRangeEnd = 762955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeBuffers(float widthScale, float heightScale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref widthScale;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScalableBufferManager.NativeMethodInfoPtr_ResizeBuffers_Public_Static_Void_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00023368 File Offset: 0x00021568
		// Note: this type is marked as 'beforefieldinit'.
		static ScalableBufferManager()
		{
			Il2CppClassPointerStore<ScalableBufferManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ScalableBufferManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScalableBufferManager>.NativeClassPtr);
			ScalableBufferManager.NativeMethodInfoPtr_get_widthScaleFactor_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScalableBufferManager>.NativeClassPtr, 100664051);
			ScalableBufferManager.NativeMethodInfoPtr_get_heightScaleFactor_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScalableBufferManager>.NativeClassPtr, 100664052);
			ScalableBufferManager.NativeMethodInfoPtr_ResizeBuffers_Public_Static_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScalableBufferManager>.NativeClassPtr, 100664053);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ScalableBufferManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeMethodInfoPtr_get_widthScaleFactor_Public_Static_get_Single_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeMethodInfoPtr_get_heightScaleFactor_Public_Static_get_Single_0;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeMethodInfoPtr_ResizeBuffers_Public_Static_Void_Single_Single_0;
	}
}
