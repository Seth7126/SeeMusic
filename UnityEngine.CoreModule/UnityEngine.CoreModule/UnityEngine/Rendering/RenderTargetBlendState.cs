using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008F0 RID: 2288
	[StructLayout(2)]
	public struct RenderTargetBlendState
	{
		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x000997CC File Offset: 0x000979CC
		public unsafe static RenderTargetBlendState defaultValue
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 844096, RefRangeEnd = 844104, XrefRangeStart = 844096, XrefRangeEnd = 844096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBlendState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_RenderTargetBlendState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x00099810 File Offset: 0x00097A10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844104, RefRangeEnd = 844106, XrefRangeStart = 844104, XrefRangeEnd = 844104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetBlendState(ColorWriteMask writeMask = ColorWriteMask.All, BlendMode sourceColorBlendMode = BlendMode.One, BlendMode destinationColorBlendMode = BlendMode.Zero, BlendMode sourceAlphaBlendMode = BlendMode.One, BlendMode destinationAlphaBlendMode = BlendMode.Zero, BlendOp colorBlendOperation = BlendOp.Add, BlendOp alphaBlendOperation = BlendOp.Add)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref writeMask;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceColorBlendMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationColorBlendMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceAlphaBlendMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationAlphaBlendMode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBlendOperation;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alphaBlendOperation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBlendState.NativeMethodInfoPtr__ctor_Public_Void_ColorWriteMask_BlendMode_BlendMode_BlendMode_BlendMode_BlendOp_BlendOp_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x000998C8 File Offset: 0x00097AC8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 844106, RefRangeEnd = 844114, XrefRangeStart = 844106, XrefRangeEnd = 844106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(RenderTargetBlendState other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderTargetBlendState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x0009991C File Offset: 0x00097B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844114, XrefRangeEnd = 844117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x00099974 File Offset: 0x00097B74
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 844124, RefRangeEnd = 844132, XrefRangeStart = 844117, XrefRangeEnd = 844124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderTargetBlendState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x000999B8 File Offset: 0x00097BB8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderTargetBlendState()
		{
			Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "RenderTargetBlendState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr);
			RenderTargetBlendState.NativeFieldInfoPtr_m_WriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_WriteMask");
			RenderTargetBlendState.NativeFieldInfoPtr_m_SourceColorBlendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_SourceColorBlendMode");
			RenderTargetBlendState.NativeFieldInfoPtr_m_DestinationColorBlendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_DestinationColorBlendMode");
			RenderTargetBlendState.NativeFieldInfoPtr_m_SourceAlphaBlendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_SourceAlphaBlendMode");
			RenderTargetBlendState.NativeFieldInfoPtr_m_DestinationAlphaBlendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_DestinationAlphaBlendMode");
			RenderTargetBlendState.NativeFieldInfoPtr_m_ColorBlendOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_ColorBlendOperation");
			RenderTargetBlendState.NativeFieldInfoPtr_m_AlphaBlendOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_AlphaBlendOperation");
			RenderTargetBlendState.NativeFieldInfoPtr_m_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, "m_Padding");
			RenderTargetBlendState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_RenderTargetBlendState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, 100666783);
			RenderTargetBlendState.NativeMethodInfoPtr__ctor_Public_Void_ColorWriteMask_BlendMode_BlendMode_BlendMode_BlendMode_BlendOp_BlendOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, 100666784);
			RenderTargetBlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderTargetBlendState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, 100666785);
			RenderTargetBlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, 100666786);
			RenderTargetBlendState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, 100666787);
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x00099AEC File Offset: 0x00097CEC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderTargetBlendState>.NativeClassPtr, ref this));
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06002FA6 RID: 12198 RVA: 0x00099B00 File Offset: 0x00097D00
		// (set) Token: 0x06002FA7 RID: 12199 RVA: 0x00099B18 File Offset: 0x00097D18
		public ColorWriteMask writeMask
		{
			get
			{
				return (ColorWriteMask)this.m_WriteMask;
			}
			set
			{
				this.m_WriteMask = (byte)value;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x00099B24 File Offset: 0x00097D24
		// (set) Token: 0x06002FA9 RID: 12201 RVA: 0x00099B3C File Offset: 0x00097D3C
		public BlendMode sourceColorBlendMode
		{
			get
			{
				return (BlendMode)this.m_SourceColorBlendMode;
			}
			set
			{
				this.m_SourceColorBlendMode = (byte)value;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x00099B48 File Offset: 0x00097D48
		// (set) Token: 0x06002FAB RID: 12203 RVA: 0x00099B60 File Offset: 0x00097D60
		public BlendMode destinationColorBlendMode
		{
			get
			{
				return (BlendMode)this.m_DestinationColorBlendMode;
			}
			set
			{
				this.m_DestinationColorBlendMode = (byte)value;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x00099B6C File Offset: 0x00097D6C
		// (set) Token: 0x06002FAD RID: 12205 RVA: 0x00099B84 File Offset: 0x00097D84
		public BlendMode sourceAlphaBlendMode
		{
			get
			{
				return (BlendMode)this.m_SourceAlphaBlendMode;
			}
			set
			{
				this.m_SourceAlphaBlendMode = (byte)value;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x00099B90 File Offset: 0x00097D90
		// (set) Token: 0x06002FAF RID: 12207 RVA: 0x00099BA8 File Offset: 0x00097DA8
		public BlendMode destinationAlphaBlendMode
		{
			get
			{
				return (BlendMode)this.m_DestinationAlphaBlendMode;
			}
			set
			{
				this.m_DestinationAlphaBlendMode = (byte)value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x00099BB4 File Offset: 0x00097DB4
		// (set) Token: 0x06002FB1 RID: 12209 RVA: 0x00099BCC File Offset: 0x00097DCC
		public BlendOp colorBlendOperation
		{
			get
			{
				return (BlendOp)this.m_ColorBlendOperation;
			}
			set
			{
				this.m_ColorBlendOperation = (byte)value;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002FB2 RID: 12210 RVA: 0x00099BD8 File Offset: 0x00097DD8
		// (set) Token: 0x06002FB3 RID: 12211 RVA: 0x00099BF0 File Offset: 0x00097DF0
		public BlendOp alphaBlendOperation
		{
			get
			{
				return (BlendOp)this.m_AlphaBlendOperation;
			}
			set
			{
				this.m_AlphaBlendOperation = (byte)value;
			}
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x00099BFC File Offset: 0x00097DFC
		public static bool operator ==(RenderTargetBlendState left, RenderTargetBlendState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x00099C18 File Offset: 0x00097E18
		public static bool operator !=(RenderTargetBlendState left, RenderTargetBlendState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001DEF RID: 7663
		private static readonly IntPtr NativeFieldInfoPtr_m_WriteMask;

		// Token: 0x04001DF0 RID: 7664
		private static readonly IntPtr NativeFieldInfoPtr_m_SourceColorBlendMode;

		// Token: 0x04001DF1 RID: 7665
		private static readonly IntPtr NativeFieldInfoPtr_m_DestinationColorBlendMode;

		// Token: 0x04001DF2 RID: 7666
		private static readonly IntPtr NativeFieldInfoPtr_m_SourceAlphaBlendMode;

		// Token: 0x04001DF3 RID: 7667
		private static readonly IntPtr NativeFieldInfoPtr_m_DestinationAlphaBlendMode;

		// Token: 0x04001DF4 RID: 7668
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorBlendOperation;

		// Token: 0x04001DF5 RID: 7669
		private static readonly IntPtr NativeFieldInfoPtr_m_AlphaBlendOperation;

		// Token: 0x04001DF6 RID: 7670
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding;

		// Token: 0x04001DF7 RID: 7671
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultValue_Public_Static_get_RenderTargetBlendState_0;

		// Token: 0x04001DF8 RID: 7672
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ColorWriteMask_BlendMode_BlendMode_BlendMode_BlendMode_BlendOp_BlendOp_0;

		// Token: 0x04001DF9 RID: 7673
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderTargetBlendState_0;

		// Token: 0x04001DFA RID: 7674
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001DFB RID: 7675
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001DFC RID: 7676
		[FieldOffset(0)]
		public byte m_WriteMask;

		// Token: 0x04001DFD RID: 7677
		[FieldOffset(1)]
		public byte m_SourceColorBlendMode;

		// Token: 0x04001DFE RID: 7678
		[FieldOffset(2)]
		public byte m_DestinationColorBlendMode;

		// Token: 0x04001DFF RID: 7679
		[FieldOffset(3)]
		public byte m_SourceAlphaBlendMode;

		// Token: 0x04001E00 RID: 7680
		[FieldOffset(4)]
		public byte m_DestinationAlphaBlendMode;

		// Token: 0x04001E01 RID: 7681
		[FieldOffset(5)]
		public byte m_ColorBlendOperation;

		// Token: 0x04001E02 RID: 7682
		[FieldOffset(6)]
		public byte m_AlphaBlendOperation;

		// Token: 0x04001E03 RID: 7683
		[FieldOffset(7)]
		public byte m_Padding;
	}
}
