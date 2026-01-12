using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008C8 RID: 2248
	[StructLayout(2)]
	public struct BlendState
	{
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x00092D98 File Offset: 0x00090F98
		public unsafe static BlendState defaultValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843159, RefRangeEnd = 843160, XrefRangeStart = 843158, XrefRangeEnd = 843159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlendState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_BlendState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x00092DDC File Offset: 0x00090FDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843173, RefRangeEnd = 843174, XrefRangeStart = 843160, XrefRangeEnd = 843173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BlendState(bool separateMRTBlend = false, bool alphaToMask = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref separateMRTBlend;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alphaToMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlendState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x0009315C File Offset: 0x0009135C
		// (set) Token: 0x06002E0D RID: 11789 RVA: 0x00092E34 File Offset: 0x00091034
		public unsafe RenderTargetBlendState blendState0
		{
			get
			{
				return this.m_BlendState0;
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlendState.NativeMethodInfoPtr_set_blendState0_Public_set_Void_RenderTargetBlendState_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x00092E7C File Offset: 0x0009107C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843182, RefRangeEnd = 843184, XrefRangeStart = 843174, XrefRangeEnd = 843182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(BlendState other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_BlendState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x00092ED0 File Offset: 0x000910D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843184, XrefRangeEnd = 843188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x00092F28 File Offset: 0x00091128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843198, RefRangeEnd = 843199, XrefRangeStart = 843188, XrefRangeEnd = 843198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlendState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x00092F6C File Offset: 0x0009116C
		// Note: this type is marked as 'beforefieldinit'.
		static BlendState()
		{
			Il2CppClassPointerStore<BlendState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "BlendState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BlendState>.NativeClassPtr);
			BlendState.NativeFieldInfoPtr_m_BlendState0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState0");
			BlendState.NativeFieldInfoPtr_m_BlendState1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState1");
			BlendState.NativeFieldInfoPtr_m_BlendState2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState2");
			BlendState.NativeFieldInfoPtr_m_BlendState3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState3");
			BlendState.NativeFieldInfoPtr_m_BlendState4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState4");
			BlendState.NativeFieldInfoPtr_m_BlendState5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState5");
			BlendState.NativeFieldInfoPtr_m_BlendState6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState6");
			BlendState.NativeFieldInfoPtr_m_BlendState7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_BlendState7");
			BlendState.NativeFieldInfoPtr_m_SeparateMRTBlendStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_SeparateMRTBlendStates");
			BlendState.NativeFieldInfoPtr_m_AlphaToMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_AlphaToMask");
			BlendState.NativeFieldInfoPtr_m_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlendState>.NativeClassPtr, "m_Padding");
			BlendState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_BlendState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlendState>.NativeClassPtr, 100666608);
			BlendState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlendState>.NativeClassPtr, 100666609);
			BlendState.NativeMethodInfoPtr_set_blendState0_Public_set_Void_RenderTargetBlendState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlendState>.NativeClassPtr, 100666610);
			BlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_BlendState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlendState>.NativeClassPtr, 100666611);
			BlendState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlendState>.NativeClassPtr, 100666612);
			BlendState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlendState>.NativeClassPtr, 100666613);
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000930F0 File Offset: 0x000912F0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BlendState>.NativeClassPtr, ref this));
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x00093104 File Offset: 0x00091304
		// (set) Token: 0x06002E14 RID: 11796 RVA: 0x00093121 File Offset: 0x00091321
		public bool separateMRTBlendStates
		{
			get
			{
				return Convert.ToBoolean(this.m_SeparateMRTBlendStates);
			}
			set
			{
				this.m_SeparateMRTBlendStates = Convert.ToByte(value);
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x00093130 File Offset: 0x00091330
		// (set) Token: 0x06002E16 RID: 11798 RVA: 0x0009314D File Offset: 0x0009134D
		public bool alphaToMask
		{
			get
			{
				return Convert.ToBoolean(this.m_AlphaToMask);
			}
			set
			{
				this.m_AlphaToMask = Convert.ToByte(value);
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x00093174 File Offset: 0x00091374
		// (set) Token: 0x06002E19 RID: 11801 RVA: 0x0009318C File Offset: 0x0009138C
		public RenderTargetBlendState blendState1
		{
			get
			{
				return this.m_BlendState1;
			}
			set
			{
				this.m_BlendState1 = value;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x00093198 File Offset: 0x00091398
		// (set) Token: 0x06002E1B RID: 11803 RVA: 0x000931B0 File Offset: 0x000913B0
		public RenderTargetBlendState blendState2
		{
			get
			{
				return this.m_BlendState2;
			}
			set
			{
				this.m_BlendState2 = value;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x000931BC File Offset: 0x000913BC
		// (set) Token: 0x06002E1D RID: 11805 RVA: 0x000931D4 File Offset: 0x000913D4
		public RenderTargetBlendState blendState3
		{
			get
			{
				return this.m_BlendState3;
			}
			set
			{
				this.m_BlendState3 = value;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x000931E0 File Offset: 0x000913E0
		// (set) Token: 0x06002E1F RID: 11807 RVA: 0x000931F8 File Offset: 0x000913F8
		public RenderTargetBlendState blendState4
		{
			get
			{
				return this.m_BlendState4;
			}
			set
			{
				this.m_BlendState4 = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x00093204 File Offset: 0x00091404
		// (set) Token: 0x06002E21 RID: 11809 RVA: 0x0009321C File Offset: 0x0009141C
		public RenderTargetBlendState blendState5
		{
			get
			{
				return this.m_BlendState5;
			}
			set
			{
				this.m_BlendState5 = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x00093228 File Offset: 0x00091428
		// (set) Token: 0x06002E23 RID: 11811 RVA: 0x00093240 File Offset: 0x00091440
		public RenderTargetBlendState blendState6
		{
			get
			{
				return this.m_BlendState6;
			}
			set
			{
				this.m_BlendState6 = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x0009324C File Offset: 0x0009144C
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x00093264 File Offset: 0x00091464
		public RenderTargetBlendState blendState7
		{
			get
			{
				return this.m_BlendState7;
			}
			set
			{
				this.m_BlendState7 = value;
			}
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x00093270 File Offset: 0x00091470
		public static bool operator ==(BlendState left, BlendState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x0009328C File Offset: 0x0009148C
		public static bool operator !=(BlendState left, BlendState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001C0C RID: 7180
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState0;

		// Token: 0x04001C0D RID: 7181
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState1;

		// Token: 0x04001C0E RID: 7182
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState2;

		// Token: 0x04001C0F RID: 7183
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState3;

		// Token: 0x04001C10 RID: 7184
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState4;

		// Token: 0x04001C11 RID: 7185
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState5;

		// Token: 0x04001C12 RID: 7186
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState6;

		// Token: 0x04001C13 RID: 7187
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState7;

		// Token: 0x04001C14 RID: 7188
		private static readonly IntPtr NativeFieldInfoPtr_m_SeparateMRTBlendStates;

		// Token: 0x04001C15 RID: 7189
		private static readonly IntPtr NativeFieldInfoPtr_m_AlphaToMask;

		// Token: 0x04001C16 RID: 7190
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding;

		// Token: 0x04001C17 RID: 7191
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultValue_Public_Static_get_BlendState_0;

		// Token: 0x04001C18 RID: 7192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0;

		// Token: 0x04001C19 RID: 7193
		private static readonly IntPtr NativeMethodInfoPtr_set_blendState0_Public_set_Void_RenderTargetBlendState_0;

		// Token: 0x04001C1A RID: 7194
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_BlendState_0;

		// Token: 0x04001C1B RID: 7195
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001C1C RID: 7196
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001C1D RID: 7197
		[FieldOffset(0)]
		public RenderTargetBlendState m_BlendState0;

		// Token: 0x04001C1E RID: 7198
		[FieldOffset(8)]
		public RenderTargetBlendState m_BlendState1;

		// Token: 0x04001C1F RID: 7199
		[FieldOffset(16)]
		public RenderTargetBlendState m_BlendState2;

		// Token: 0x04001C20 RID: 7200
		[FieldOffset(24)]
		public RenderTargetBlendState m_BlendState3;

		// Token: 0x04001C21 RID: 7201
		[FieldOffset(32)]
		public RenderTargetBlendState m_BlendState4;

		// Token: 0x04001C22 RID: 7202
		[FieldOffset(40)]
		public RenderTargetBlendState m_BlendState5;

		// Token: 0x04001C23 RID: 7203
		[FieldOffset(48)]
		public RenderTargetBlendState m_BlendState6;

		// Token: 0x04001C24 RID: 7204
		[FieldOffset(56)]
		public RenderTargetBlendState m_BlendState7;

		// Token: 0x04001C25 RID: 7205
		[FieldOffset(64)]
		public byte m_SeparateMRTBlendStates;

		// Token: 0x04001C26 RID: 7206
		[FieldOffset(65)]
		public byte m_AlphaToMask;

		// Token: 0x04001C27 RID: 7207
		[FieldOffset(66)]
		public short m_Padding;
	}
}
