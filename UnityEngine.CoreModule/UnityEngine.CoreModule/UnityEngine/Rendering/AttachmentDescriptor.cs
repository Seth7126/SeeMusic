using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	// Token: 0x020008C7 RID: 2247
	[StructLayout(2)]
	public struct AttachmentDescriptor
	{
		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x00092C4C File Offset: 0x00090E4C
		// (set) Token: 0x06002DEE RID: 11758 RVA: 0x00092644 File Offset: 0x00090844
		public unsafe RenderBufferLoadAction loadAction
		{
			get
			{
				return this.m_LoadAction;
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_set_loadAction_Public_set_Void_RenderBufferLoadAction_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x00092C64 File Offset: 0x00090E64
		// (set) Token: 0x06002DEF RID: 11759 RVA: 0x0009268C File Offset: 0x0009088C
		public unsafe RenderBufferStoreAction storeAction
		{
			get
			{
				return this.m_StoreAction;
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 760509, RefRangeEnd = 760527, XrefRangeStart = 760509, XrefRangeEnd = 760527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_set_storeAction_Public_set_Void_RenderBufferStoreAction_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x000926D4 File Offset: 0x000908D4
		// (set) Token: 0x06002DFF RID: 11775 RVA: 0x00092C7C File Offset: 0x00090E7C
		public unsafe UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_get_graphicsFormat_Public_get_GraphicsFormat_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Format = value;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x00092718 File Offset: 0x00090918
		// (set) Token: 0x06002DF2 RID: 11762 RVA: 0x0009275C File Offset: 0x0009095C
		public unsafe RenderTargetIdentifier loadStoreTarget
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 843106, RefRangeEnd = 843110, XrefRangeStart = 843106, XrefRangeEnd = 843106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_get_loadStoreTarget_Public_get_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 843110, RefRangeEnd = 843112, XrefRangeStart = 843110, XrefRangeEnd = 843110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_set_loadStoreTarget_Public_set_Void_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000927A4 File Offset: 0x000909A4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 843112, RefRangeEnd = 843116, XrefRangeStart = 843112, XrefRangeEnd = 843112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(RenderTargetIdentifier target, bool loadExistingContents, bool storeResults)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadExistingContents;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeResults;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_Boolean_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x00092810 File Offset: 0x00090A10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843116, RefRangeEnd = 843117, XrefRangeStart = 843116, XrefRangeEnd = 843116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureResolveTarget(RenderTargetIdentifier target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_ConfigureResolveTarget_Public_Void_RenderTargetIdentifier_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x00092858 File Offset: 0x00090A58
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 843117, RefRangeEnd = 843121, XrefRangeStart = 843117, XrefRangeEnd = 843117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureClear(Color clearColor, float clearDepth = 1f, uint clearStencil = 0U)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearColor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearDepth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearStencil;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_ConfigureClear_Public_Void_Color_Single_UInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000928C4 File Offset: 0x00090AC4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 843125, RefRangeEnd = 843131, XrefRangeStart = 843121, XrefRangeEnd = 843125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttachmentDescriptor(UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr__ctor_Public_Void_GraphicsFormat_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x0009290C File Offset: 0x00090B0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843139, RefRangeEnd = 843141, XrefRangeStart = 843131, XrefRangeEnd = 843139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AttachmentDescriptor other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AttachmentDescriptor_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x00092960 File Offset: 0x00090B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843141, XrefRangeEnd = 843145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000929B8 File Offset: 0x00090BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843145, XrefRangeEnd = 843156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x000929FC File Offset: 0x00090BFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843157, RefRangeEnd = 843158, XrefRangeStart = 843156, XrefRangeEnd = 843157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(AttachmentDescriptor left, AttachmentDescriptor right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachmentDescriptor.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_AttachmentDescriptor_AttachmentDescriptor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x00092A64 File Offset: 0x00090C64
		// Note: this type is marked as 'beforefieldinit'.
		static AttachmentDescriptor()
		{
			Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "AttachmentDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr);
			AttachmentDescriptor.NativeFieldInfoPtr_m_LoadAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_LoadAction");
			AttachmentDescriptor.NativeFieldInfoPtr_m_StoreAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_StoreAction");
			AttachmentDescriptor.NativeFieldInfoPtr_m_Format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_Format");
			AttachmentDescriptor.NativeFieldInfoPtr_m_LoadStoreTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_LoadStoreTarget");
			AttachmentDescriptor.NativeFieldInfoPtr_m_ResolveTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_ResolveTarget");
			AttachmentDescriptor.NativeFieldInfoPtr_m_ClearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_ClearColor");
			AttachmentDescriptor.NativeFieldInfoPtr_m_ClearDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_ClearDepth");
			AttachmentDescriptor.NativeFieldInfoPtr_m_ClearStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, "m_ClearStencil");
			AttachmentDescriptor.NativeMethodInfoPtr_set_loadAction_Public_set_Void_RenderBufferLoadAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666595);
			AttachmentDescriptor.NativeMethodInfoPtr_set_storeAction_Public_set_Void_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666596);
			AttachmentDescriptor.NativeMethodInfoPtr_get_graphicsFormat_Public_get_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666597);
			AttachmentDescriptor.NativeMethodInfoPtr_get_loadStoreTarget_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666598);
			AttachmentDescriptor.NativeMethodInfoPtr_set_loadStoreTarget_Public_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666599);
			AttachmentDescriptor.NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666600);
			AttachmentDescriptor.NativeMethodInfoPtr_ConfigureResolveTarget_Public_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666601);
			AttachmentDescriptor.NativeMethodInfoPtr_ConfigureClear_Public_Void_Color_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666602);
			AttachmentDescriptor.NativeMethodInfoPtr__ctor_Public_Void_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666603);
			AttachmentDescriptor.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AttachmentDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666604);
			AttachmentDescriptor.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666605);
			AttachmentDescriptor.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666606);
			AttachmentDescriptor.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_AttachmentDescriptor_AttachmentDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, 100666607);
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x00092C38 File Offset: 0x00090E38
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AttachmentDescriptor>.NativeClassPtr, ref this));
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x00092C88 File Offset: 0x00090E88
		// (set) Token: 0x06002E01 RID: 11777 RVA: 0x00092CDB File Offset: 0x00090EDB
		public RenderTextureFormat format
		{
			get
			{
				bool flag = (UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsDepthFormat(this.m_Format) || UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsStencilFormat(this.m_Format)) && this.m_Format != UnityEngine.Experimental.Rendering.GraphicsFormat.ShadowAuto;
				RenderTextureFormat renderTextureFormat;
				if (flag)
				{
					renderTextureFormat = RenderTextureFormat.Depth;
				}
				else
				{
					renderTextureFormat = UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetRenderTextureFormat(this.m_Format);
				}
				return renderTextureFormat;
			}
			set
			{
				this.m_Format = UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(value, RenderTextureReadWrite.Default);
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x00092CEC File Offset: 0x00090EEC
		// (set) Token: 0x06002E03 RID: 11779 RVA: 0x00092D04 File Offset: 0x00090F04
		public RenderTargetIdentifier resolveTarget
		{
			get
			{
				return this.m_ResolveTarget;
			}
			set
			{
				this.m_ResolveTarget = value;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002E04 RID: 11780 RVA: 0x00092D10 File Offset: 0x00090F10
		// (set) Token: 0x06002E05 RID: 11781 RVA: 0x00092D28 File Offset: 0x00090F28
		public Color clearColor
		{
			get
			{
				return this.m_ClearColor;
			}
			set
			{
				this.m_ClearColor = value;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x00092D34 File Offset: 0x00090F34
		// (set) Token: 0x06002E07 RID: 11783 RVA: 0x00092D4C File Offset: 0x00090F4C
		public float clearDepth
		{
			get
			{
				return this.m_ClearDepth;
			}
			set
			{
				this.m_ClearDepth = value;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002E08 RID: 11784 RVA: 0x00092D58 File Offset: 0x00090F58
		// (set) Token: 0x06002E09 RID: 11785 RVA: 0x00092D70 File Offset: 0x00090F70
		public uint clearStencil
		{
			get
			{
				return this.m_ClearStencil;
			}
			set
			{
				this.m_ClearStencil = value;
			}
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x00092D7C File Offset: 0x00090F7C
		public static bool operator ==(AttachmentDescriptor left, AttachmentDescriptor right)
		{
			return left.Equals(right);
		}

		// Token: 0x04001BEF RID: 7151
		private static readonly IntPtr NativeFieldInfoPtr_m_LoadAction;

		// Token: 0x04001BF0 RID: 7152
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreAction;

		// Token: 0x04001BF1 RID: 7153
		private static readonly IntPtr NativeFieldInfoPtr_m_Format;

		// Token: 0x04001BF2 RID: 7154
		private static readonly IntPtr NativeFieldInfoPtr_m_LoadStoreTarget;

		// Token: 0x04001BF3 RID: 7155
		private static readonly IntPtr NativeFieldInfoPtr_m_ResolveTarget;

		// Token: 0x04001BF4 RID: 7156
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearColor;

		// Token: 0x04001BF5 RID: 7157
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearDepth;

		// Token: 0x04001BF6 RID: 7158
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearStencil;

		// Token: 0x04001BF7 RID: 7159
		private static readonly IntPtr NativeMethodInfoPtr_set_loadAction_Public_set_Void_RenderBufferLoadAction_0;

		// Token: 0x04001BF8 RID: 7160
		private static readonly IntPtr NativeMethodInfoPtr_set_storeAction_Public_set_Void_RenderBufferStoreAction_0;

		// Token: 0x04001BF9 RID: 7161
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsFormat_Public_get_GraphicsFormat_0;

		// Token: 0x04001BFA RID: 7162
		private static readonly IntPtr NativeMethodInfoPtr_get_loadStoreTarget_Public_get_RenderTargetIdentifier_0;

		// Token: 0x04001BFB RID: 7163
		private static readonly IntPtr NativeMethodInfoPtr_set_loadStoreTarget_Public_set_Void_RenderTargetIdentifier_0;

		// Token: 0x04001BFC RID: 7164
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_Boolean_Boolean_0;

		// Token: 0x04001BFD RID: 7165
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureResolveTarget_Public_Void_RenderTargetIdentifier_0;

		// Token: 0x04001BFE RID: 7166
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureClear_Public_Void_Color_Single_UInt32_0;

		// Token: 0x04001BFF RID: 7167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GraphicsFormat_0;

		// Token: 0x04001C00 RID: 7168
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AttachmentDescriptor_0;

		// Token: 0x04001C01 RID: 7169
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001C02 RID: 7170
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001C03 RID: 7171
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_AttachmentDescriptor_AttachmentDescriptor_0;

		// Token: 0x04001C04 RID: 7172
		[FieldOffset(0)]
		public RenderBufferLoadAction m_LoadAction;

		// Token: 0x04001C05 RID: 7173
		[FieldOffset(4)]
		public RenderBufferStoreAction m_StoreAction;

		// Token: 0x04001C06 RID: 7174
		[FieldOffset(8)]
		public UnityEngine.Experimental.Rendering.GraphicsFormat m_Format;

		// Token: 0x04001C07 RID: 7175
		[FieldOffset(16)]
		public RenderTargetIdentifier m_LoadStoreTarget;

		// Token: 0x04001C08 RID: 7176
		[FieldOffset(56)]
		public RenderTargetIdentifier m_ResolveTarget;

		// Token: 0x04001C09 RID: 7177
		[FieldOffset(96)]
		public Color m_ClearColor;

		// Token: 0x04001C0A RID: 7178
		[FieldOffset(112)]
		public float m_ClearDepth;

		// Token: 0x04001C0B RID: 7179
		[FieldOffset(116)]
		public uint m_ClearStencil;
	}
}
