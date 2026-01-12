using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008E7 RID: 2279
	[StructLayout(2)]
	public struct RasterState
	{
		// Token: 0x06002EFD RID: 12029 RVA: 0x0009690C File Offset: 0x00094B0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843587, RefRangeEnd = 843589, XrefRangeStart = 843582, XrefRangeEnd = 843587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RasterState(CullMode cullingMode = CullMode.Back, int offsetUnits = 0, float offsetFactor = 0f, bool depthClip = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetUnits;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetFactor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthClip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RasterState.NativeMethodInfoPtr__ctor_Public_Void_CullMode_Int32_Single_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x0009698C File Offset: 0x00094B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843589, XrefRangeEnd = 843590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(RasterState other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RasterState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RasterState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000969E0 File Offset: 0x00094BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843590, XrefRangeEnd = 843596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RasterState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x00096A38 File Offset: 0x00094C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843596, XrefRangeEnd = 843599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RasterState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x00096A7C File Offset: 0x00094C7C
		// Note: this type is marked as 'beforefieldinit'.
		static RasterState()
		{
			Il2CppClassPointerStore<RasterState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "RasterState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RasterState>.NativeClassPtr);
			RasterState.NativeFieldInfoPtr_defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "defaultValue");
			RasterState.NativeFieldInfoPtr_m_CullingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_CullingMode");
			RasterState.NativeFieldInfoPtr_m_OffsetUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_OffsetUnits");
			RasterState.NativeFieldInfoPtr_m_OffsetFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_OffsetFactor");
			RasterState.NativeFieldInfoPtr_m_DepthClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_DepthClip");
			RasterState.NativeFieldInfoPtr_m_Conservative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_Conservative");
			RasterState.NativeFieldInfoPtr_m_Padding1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_Padding1");
			RasterState.NativeFieldInfoPtr_m_Padding2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RasterState>.NativeClassPtr, "m_Padding2");
			RasterState.NativeMethodInfoPtr__ctor_Public_Void_CullMode_Int32_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RasterState>.NativeClassPtr, 100666695);
			RasterState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RasterState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RasterState>.NativeClassPtr, 100666696);
			RasterState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RasterState>.NativeClassPtr, 100666697);
			RasterState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RasterState>.NativeClassPtr, 100666698);
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x00096B9C File Offset: 0x00094D9C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RasterState>.NativeClassPtr, ref this));
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002F03 RID: 12035 RVA: 0x00096BB0 File Offset: 0x00094DB0
		// (set) Token: 0x06002F04 RID: 12036 RVA: 0x00096BCE File Offset: 0x00094DCE
		public unsafe static RasterState defaultValue
		{
			get
			{
				RasterState rasterState;
				IL2CPP.il2cpp_field_static_get_value(RasterState.NativeFieldInfoPtr_defaultValue, (void*)(&rasterState));
				return rasterState;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RasterState.NativeFieldInfoPtr_defaultValue, (void*)(&value));
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002F05 RID: 12037 RVA: 0x00096BE0 File Offset: 0x00094DE0
		// (set) Token: 0x06002F06 RID: 12038 RVA: 0x00096BF8 File Offset: 0x00094DF8
		public CullMode cullingMode
		{
			get
			{
				return this.m_CullingMode;
			}
			set
			{
				this.m_CullingMode = value;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x00096C04 File Offset: 0x00094E04
		// (set) Token: 0x06002F08 RID: 12040 RVA: 0x00096C21 File Offset: 0x00094E21
		public bool depthClip
		{
			get
			{
				return Convert.ToBoolean(this.m_DepthClip);
			}
			set
			{
				this.m_DepthClip = Convert.ToByte(value);
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002F09 RID: 12041 RVA: 0x00096C30 File Offset: 0x00094E30
		// (set) Token: 0x06002F0A RID: 12042 RVA: 0x00096C4D File Offset: 0x00094E4D
		public bool conservative
		{
			get
			{
				return Convert.ToBoolean(this.m_Conservative);
			}
			set
			{
				this.m_Conservative = Convert.ToByte(value);
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x00096C5C File Offset: 0x00094E5C
		// (set) Token: 0x06002F0C RID: 12044 RVA: 0x00096C74 File Offset: 0x00094E74
		public int offsetUnits
		{
			get
			{
				return this.m_OffsetUnits;
			}
			set
			{
				this.m_OffsetUnits = value;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x00096C80 File Offset: 0x00094E80
		// (set) Token: 0x06002F0E RID: 12046 RVA: 0x00096C98 File Offset: 0x00094E98
		public float offsetFactor
		{
			get
			{
				return this.m_OffsetFactor;
			}
			set
			{
				this.m_OffsetFactor = value;
			}
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x00096CA4 File Offset: 0x00094EA4
		public static bool operator ==(RasterState left, RasterState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x00096CC0 File Offset: 0x00094EC0
		public static bool operator !=(RasterState left, RasterState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001D5D RID: 7517
		private static readonly IntPtr NativeFieldInfoPtr_defaultValue;

		// Token: 0x04001D5E RID: 7518
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingMode;

		// Token: 0x04001D5F RID: 7519
		private static readonly IntPtr NativeFieldInfoPtr_m_OffsetUnits;

		// Token: 0x04001D60 RID: 7520
		private static readonly IntPtr NativeFieldInfoPtr_m_OffsetFactor;

		// Token: 0x04001D61 RID: 7521
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthClip;

		// Token: 0x04001D62 RID: 7522
		private static readonly IntPtr NativeFieldInfoPtr_m_Conservative;

		// Token: 0x04001D63 RID: 7523
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding1;

		// Token: 0x04001D64 RID: 7524
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding2;

		// Token: 0x04001D65 RID: 7525
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CullMode_Int32_Single_Boolean_0;

		// Token: 0x04001D66 RID: 7526
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RasterState_0;

		// Token: 0x04001D67 RID: 7527
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001D68 RID: 7528
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001D69 RID: 7529
		[FieldOffset(0)]
		public CullMode m_CullingMode;

		// Token: 0x04001D6A RID: 7530
		[FieldOffset(4)]
		public int m_OffsetUnits;

		// Token: 0x04001D6B RID: 7531
		[FieldOffset(8)]
		public float m_OffsetFactor;

		// Token: 0x04001D6C RID: 7532
		[FieldOffset(12)]
		public byte m_DepthClip;

		// Token: 0x04001D6D RID: 7533
		[FieldOffset(13)]
		public byte m_Conservative;

		// Token: 0x04001D6E RID: 7534
		[FieldOffset(14)]
		public byte m_Padding1;

		// Token: 0x04001D6F RID: 7535
		[FieldOffset(15)]
		public byte m_Padding2;
	}
}
