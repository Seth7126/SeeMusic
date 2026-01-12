using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000161 RID: 353
	public sealed class GotoInstruction : IndexedBranchInstruction
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00050830 File Offset: 0x0004EA30
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861525, XrefRangeEnd = 861527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x0005087C File Offset: 0x0004EA7C
		public unsafe override int ConsumedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x000508CC File Offset: 0x0004EACC
		public unsafe override int ProducedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0005091C File Offset: 0x0004EB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861527, XrefRangeEnd = 861528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GotoInstruction(int targetIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref labelTargetGetsValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoInstruction.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x000509B4 File Offset: 0x0004EBB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 861532, RefRangeEnd = 861535, XrefRangeStart = 861528, XrefRangeEnd = 861532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoInstruction Create(int labelIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref labelTargetGetsValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoInstruction.NativeMethodInfoPtr_Create_Internal_Static_GotoInstruction_Int32_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoInstruction>(intPtr3) : null;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00050A48 File Offset: 0x0004EC48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861535, XrefRangeEnd = 861545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GotoInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00050AB0 File Offset: 0x0004ECB0
		// Note: this type is marked as 'beforefieldinit'.
		static GotoInstruction()
		{
			Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "GotoInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr);
			GotoInstruction.NativeFieldInfoPtr_s_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, "s_cache");
			GotoInstruction.NativeFieldInfoPtr__hasResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, "_hasResult");
			GotoInstruction.NativeFieldInfoPtr__hasValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, "_hasValue");
			GotoInstruction.NativeFieldInfoPtr__labelTargetGetsValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, "_labelTargetGetsValue");
			GotoInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, 100665045);
			GotoInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, 100665046);
			GotoInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, 100665047);
			GotoInstruction.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, 100665048);
			GotoInstruction.NativeMethodInfoPtr_Create_Internal_Static_GotoInstruction_Int32_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, 100665049);
			GotoInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GotoInstruction>.NativeClassPtr, 100665050);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00050BA8 File Offset: 0x0004EDA8
		public GotoInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00050BB4 File Offset: 0x0004EDB4
		// (set) Token: 0x06000D39 RID: 3385 RVA: 0x00050BDF File Offset: 0x0004EDDF
		public unsafe static Il2CppReferenceArray<GotoInstruction> s_cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GotoInstruction.NativeFieldInfoPtr_s_cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GotoInstruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GotoInstruction.NativeFieldInfoPtr_s_cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x00050BF4 File Offset: 0x0004EDF4
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x00050C1C File Offset: 0x0004EE1C
		public unsafe bool _hasResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoInstruction.NativeFieldInfoPtr__hasResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoInstruction.NativeFieldInfoPtr__hasResult)) = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x00050C40 File Offset: 0x0004EE40
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x00050C68 File Offset: 0x0004EE68
		public unsafe bool _hasValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoInstruction.NativeFieldInfoPtr__hasValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoInstruction.NativeFieldInfoPtr__hasValue)) = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00050C8C File Offset: 0x0004EE8C
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x00050CB4 File Offset: 0x0004EEB4
		public unsafe bool _labelTargetGetsValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoInstruction.NativeFieldInfoPtr__labelTargetGetsValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GotoInstruction.NativeFieldInfoPtr__labelTargetGetsValue)) = value;
			}
		}

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr_s_cache;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr__hasResult;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr__hasValue;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr__labelTargetGetsValue;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_Boolean_Boolean_0;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_GotoInstruction_Int32_Boolean_Boolean_Boolean_0;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
