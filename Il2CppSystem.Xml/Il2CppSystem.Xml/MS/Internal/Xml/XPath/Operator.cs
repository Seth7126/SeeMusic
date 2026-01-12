using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200027F RID: 639
	public class Operator : AstNode
	{
		// Token: 0x0600320A RID: 12810 RVA: 0x0010C434 File Offset: 0x0010A634
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 559057, RefRangeEnd = 559062, XrefRangeStart = 559054, XrefRangeEnd = 559057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Operator(Operator.Op op, AstNode opnd1, AstNode opnd2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Operator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(opnd1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(opnd2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operator.NativeMethodInfoPtr__ctor_Public_Void_Op_AstNode_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x0600320B RID: 12811 RVA: 0x0010C4C4 File Offset: 0x0010A6C4
		public unsafe override AstNode.AstType Type
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Operator.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x0010C520 File Offset: 0x0010A720
		public unsafe override XPathResultType ReturnType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Operator.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x0010C57C File Offset: 0x0010A77C
		// Note: this type is marked as 'beforefieldinit'.
		static Operator()
		{
			Il2CppClassPointerStore<Operator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "Operator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Operator>.NativeClassPtr);
			Operator.NativeFieldInfoPtr_s_invertOp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operator>.NativeClassPtr, "s_invertOp");
			Operator.NativeFieldInfoPtr__opType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operator>.NativeClassPtr, "_opType");
			Operator.NativeFieldInfoPtr__opnd1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operator>.NativeClassPtr, "_opnd1");
			Operator.NativeFieldInfoPtr__opnd2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operator>.NativeClassPtr, "_opnd2");
			Operator.NativeMethodInfoPtr__ctor_Public_Void_Op_AstNode_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operator>.NativeClassPtr, 100669892);
			Operator.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operator>.NativeClassPtr, 100669893);
			Operator.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operator>.NativeClassPtr, 100669894);
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x0010B5F8 File Offset: 0x001097F8
		public Operator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x0010C638 File Offset: 0x0010A838
		// (set) Token: 0x06003210 RID: 12816 RVA: 0x0010C663 File Offset: 0x0010A863
		public unsafe static Il2CppStructArray<Operator.Op> s_invertOp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Operator.NativeFieldInfoPtr_s_invertOp, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Operator.Op>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Operator.NativeFieldInfoPtr_s_invertOp, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x0010C678 File Offset: 0x0010A878
		// (set) Token: 0x06003212 RID: 12818 RVA: 0x0010C6A0 File Offset: 0x0010A8A0
		public unsafe Operator.Op _opType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operator.NativeFieldInfoPtr__opType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operator.NativeFieldInfoPtr__opType)) = value;
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06003213 RID: 12819 RVA: 0x0010C6C4 File Offset: 0x0010A8C4
		// (set) Token: 0x06003214 RID: 12820 RVA: 0x0010C6F8 File Offset: 0x0010A8F8
		public unsafe AstNode _opnd1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operator.NativeFieldInfoPtr__opnd1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operator.NativeFieldInfoPtr__opnd1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06003215 RID: 12821 RVA: 0x0010C720 File Offset: 0x0010A920
		// (set) Token: 0x06003216 RID: 12822 RVA: 0x0010C754 File Offset: 0x0010A954
		public unsafe AstNode _opnd2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operator.NativeFieldInfoPtr__opnd2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operator.NativeFieldInfoPtr__opnd2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040027A7 RID: 10151
		private static readonly IntPtr NativeFieldInfoPtr_s_invertOp;

		// Token: 0x040027A8 RID: 10152
		private static readonly IntPtr NativeFieldInfoPtr__opType;

		// Token: 0x040027A9 RID: 10153
		private static readonly IntPtr NativeFieldInfoPtr__opnd1;

		// Token: 0x040027AA RID: 10154
		private static readonly IntPtr NativeFieldInfoPtr__opnd2;

		// Token: 0x040027AB RID: 10155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Op_AstNode_AstNode_0;

		// Token: 0x040027AC RID: 10156
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0;

		// Token: 0x040027AD RID: 10157
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0;

		// Token: 0x02000280 RID: 640
		public enum Op
		{
			// Token: 0x040027AF RID: 10159
			EnumValue0,
			// Token: 0x040027B0 RID: 10160
			OR,
			// Token: 0x040027B1 RID: 10161
			EnumValue2,
			// Token: 0x040027B2 RID: 10162
			EQ,
			// Token: 0x040027B3 RID: 10163
			NE,
			// Token: 0x040027B4 RID: 10164
			LT,
			// Token: 0x040027B5 RID: 10165
			LE,
			// Token: 0x040027B6 RID: 10166
			GT,
			// Token: 0x040027B7 RID: 10167
			GE,
			// Token: 0x040027B8 RID: 10168
			EnumValue9,
			// Token: 0x040027B9 RID: 10169
			EnumValue10,
			// Token: 0x040027BA RID: 10170
			EnumValue11,
			// Token: 0x040027BB RID: 10171
			EnumValue12,
			// Token: 0x040027BC RID: 10172
			EnumValue13,
			// Token: 0x040027BD RID: 10173
			EnumValue14
		}
	}
}
