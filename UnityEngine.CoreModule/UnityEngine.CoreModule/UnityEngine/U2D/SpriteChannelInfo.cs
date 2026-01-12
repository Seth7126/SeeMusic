using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.U2D
{
	// Token: 0x02000684 RID: 1668
	[StructLayout(2)]
	public struct SpriteChannelInfo
	{
		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060022DE RID: 8926 RVA: 0x00070284 File Offset: 0x0006E484
		// (set) Token: 0x060022E4 RID: 8932 RVA: 0x0007047A File Offset: 0x0006E67A
		public unsafe void* buffer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 836494, RefRangeEnd = 836495, XrefRangeStart = 836493, XrefRangeEnd = 836494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteChannelInfo.NativeMethodInfoPtr_get_buffer_Public_get_ptr_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
			}
			set
			{
				this.m_Buffer = (IntPtr)value;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x000702CC File Offset: 0x0006E4CC
		// (set) Token: 0x060022E5 RID: 8933 RVA: 0x00070489 File Offset: 0x0006E689
		public unsafe int count
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteChannelInfo.NativeMethodInfoPtr_get_count_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Count = value;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x00070310 File Offset: 0x0006E510
		// (set) Token: 0x060022E6 RID: 8934 RVA: 0x00070493 File Offset: 0x0006E693
		public unsafe int offset
		{
			[CallerCount(99)]
			[CachedScanResults(RefRangeStart = 749198, RefRangeEnd = 749297, XrefRangeStart = 749198, XrefRangeEnd = 749297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteChannelInfo.NativeMethodInfoPtr_get_offset_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Offset = value;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060022E1 RID: 8929 RVA: 0x00070354 File Offset: 0x0006E554
		// (set) Token: 0x060022E7 RID: 8935 RVA: 0x0007049D File Offset: 0x0006E69D
		public unsafe int stride
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteChannelInfo.NativeMethodInfoPtr_get_stride_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Stride = value;
			}
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x00070398 File Offset: 0x0006E598
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteChannelInfo()
		{
			Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.U2D", "SpriteChannelInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr);
			SpriteChannelInfo.NativeFieldInfoPtr_m_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, "m_Buffer");
			SpriteChannelInfo.NativeFieldInfoPtr_m_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, "m_Count");
			SpriteChannelInfo.NativeFieldInfoPtr_m_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, "m_Offset");
			SpriteChannelInfo.NativeFieldInfoPtr_m_Stride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, "m_Stride");
			SpriteChannelInfo.NativeMethodInfoPtr_get_buffer_Public_get_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, 100665934);
			SpriteChannelInfo.NativeMethodInfoPtr_get_count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, 100665935);
			SpriteChannelInfo.NativeMethodInfoPtr_get_offset_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, 100665936);
			SpriteChannelInfo.NativeMethodInfoPtr_get_stride_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, 100665937);
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x00070468 File Offset: 0x0006E668
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SpriteChannelInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x0400159F RID: 5535
		private static readonly IntPtr NativeFieldInfoPtr_m_Buffer;

		// Token: 0x040015A0 RID: 5536
		private static readonly IntPtr NativeFieldInfoPtr_m_Count;

		// Token: 0x040015A1 RID: 5537
		private static readonly IntPtr NativeFieldInfoPtr_m_Offset;

		// Token: 0x040015A2 RID: 5538
		private static readonly IntPtr NativeFieldInfoPtr_m_Stride;

		// Token: 0x040015A3 RID: 5539
		private static readonly IntPtr NativeMethodInfoPtr_get_buffer_Public_get_ptr_Void_0;

		// Token: 0x040015A4 RID: 5540
		private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_get_Int32_0;

		// Token: 0x040015A5 RID: 5541
		private static readonly IntPtr NativeMethodInfoPtr_get_offset_Public_get_Int32_0;

		// Token: 0x040015A6 RID: 5542
		private static readonly IntPtr NativeMethodInfoPtr_get_stride_Public_get_Int32_0;

		// Token: 0x040015A7 RID: 5543
		[FieldOffset(0)]
		public IntPtr m_Buffer;

		// Token: 0x040015A8 RID: 5544
		[FieldOffset(8)]
		public int m_Count;

		// Token: 0x040015A9 RID: 5545
		[FieldOffset(12)]
		public int m_Offset;

		// Token: 0x040015AA RID: 5546
		[FieldOffset(16)]
		public int m_Stride;
	}
}
