using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002F2 RID: 754
	public sealed class CastToEnumInstruction : CastInstruction
	{
		// Token: 0x060018B2 RID: 6322 RVA: 0x0008A4F4 File Offset: 0x000886F4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CastToEnumInstruction(Type t)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CastToEnumInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastToEnumInstruction.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x0008A558 File Offset: 0x00088758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870878, XrefRangeEnd = 870885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CastToEnumInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0008A5C0 File Offset: 0x000887C0
		// Note: this type is marked as 'beforefieldinit'.
		static CastToEnumInstruction()
		{
			Il2CppClassPointerStore<CastToEnumInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "CastToEnumInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CastToEnumInstruction>.NativeClassPtr);
			CastToEnumInstruction.NativeFieldInfoPtr__t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CastToEnumInstruction>.NativeClassPtr, "_t");
			CastToEnumInstruction.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastToEnumInstruction>.NativeClassPtr, 100666322);
			CastToEnumInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CastToEnumInstruction>.NativeClassPtr, 100666323);
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0008A032 File Offset: 0x00088232
		public CastToEnumInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x0008A62C File Offset: 0x0008882C
		// (set) Token: 0x060018B7 RID: 6327 RVA: 0x0008A660 File Offset: 0x00088860
		public unsafe Type _t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CastToEnumInstruction.NativeFieldInfoPtr__t);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CastToEnumInstruction.NativeFieldInfoPtr__t), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010A9 RID: 4265
		private static readonly IntPtr NativeFieldInfoPtr__t;

		// Token: 0x040010AA RID: 4266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x040010AB RID: 4267
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
