using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002F3 RID: 755
	public sealed class CastReferenceToEnumInstruction : CastInstruction
	{
		// Token: 0x060018B8 RID: 6328 RVA: 0x0008A688 File Offset: 0x00088888
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CastReferenceToEnumInstruction(Type t)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastReferenceToEnumInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastReferenceToEnumInstruction.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0008A6EC File Offset: 0x000888EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870885, XrefRangeEnd = 870961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastReferenceToEnumInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0008A754 File Offset: 0x00088954
		// Note: this type is marked as 'beforefieldinit'.
		static CastReferenceToEnumInstruction()
		{
			Il2CppClassPointerStore<CastReferenceToEnumInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "CastReferenceToEnumInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastReferenceToEnumInstruction>.NativeClassPtr);
			CastReferenceToEnumInstruction.NativeFieldInfoPtr__t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastReferenceToEnumInstruction>.NativeClassPtr, "_t");
			CastReferenceToEnumInstruction.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastReferenceToEnumInstruction>.NativeClassPtr, 100666324);
			CastReferenceToEnumInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastReferenceToEnumInstruction>.NativeClassPtr, 100666325);
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0008A032 File Offset: 0x00088232
		public CastReferenceToEnumInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x0008A7C0 File Offset: 0x000889C0
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x0008A7F4 File Offset: 0x000889F4
		public unsafe Type _t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CastReferenceToEnumInstruction.NativeFieldInfoPtr__t);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CastReferenceToEnumInstruction.NativeFieldInfoPtr__t), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010AC RID: 4268
		private static readonly IntPtr NativeFieldInfoPtr__t;

		// Token: 0x040010AD RID: 4269
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x040010AE RID: 4270
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
