using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001D6 RID: 470
	public sealed class LabelInfo : Object
	{
		// Token: 0x06001172 RID: 4466 RVA: 0x00062F84 File Offset: 0x00061184
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 864534, RefRangeEnd = 864539, XrefRangeStart = 864524, XrefRangeEnd = 864534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LabelInfo(LabelTarget node)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr__ctor_Internal_Void_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00062FE8 File Offset: 0x000611E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 864541, RefRangeEnd = 864544, XrefRangeStart = 864539, XrefRangeEnd = 864541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BranchLabel GetLabel(LightCompiler compiler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(compiler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_GetLabel_Internal_BranchLabel_LightCompiler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BranchLabel>(intPtr3) : null;
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00063058 File Offset: 0x00061258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864544, XrefRangeEnd = 864548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reference(LabelScopeInfo block)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_Reference_Internal_Void_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000630B4 File Offset: 0x000612B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 864595, RefRangeEnd = 864599, XrefRangeStart = 864548, XrefRangeEnd = 864595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Define(LabelScopeInfo block)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_Define_Internal_Void_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00063110 File Offset: 0x00061310
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 864631, RefRangeEnd = 864635, XrefRangeStart = 864599, XrefRangeEnd = 864631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateJump(LabelScopeInfo reference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reference);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_ValidateJump_Private_Void_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0006316C File Offset: 0x0006136C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864635, XrefRangeEnd = 864636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateFinish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_ValidateFinish_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000631B0 File Offset: 0x000613B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864636, XrefRangeEnd = 864638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureLabel(LightCompiler compiler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(compiler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_EnsureLabel_Private_Void_LightCompiler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0006320C File Offset: 0x0006140C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864638, XrefRangeEnd = 864643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DefinedIn(LabelScopeInfo scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scope);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_DefinedIn_Private_Boolean_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x00063274 File Offset: 0x00061474
		public unsafe bool HasDefinitions
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 568318, RefRangeEnd = 568328, XrefRangeStart = 568318, XrefRangeEnd = 568328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_get_HasDefinitions_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x000632C4 File Offset: 0x000614C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 864657, RefRangeEnd = 864658, XrefRangeStart = 864643, XrefRangeEnd = 864657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LabelScopeInfo FirstDefinition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_FirstDefinition_Private_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelScopeInfo>(intPtr3) : null;
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0006331C File Offset: 0x0006151C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864658, XrefRangeEnd = 864675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDefinition(LabelScopeInfo scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scope);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_AddDefinition_Private_Void_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x00063378 File Offset: 0x00061578
		public unsafe bool HasMultipleDefinitions
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 864676, RefRangeEnd = 864678, XrefRangeStart = 864675, XrefRangeEnd = 864676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.NativeMethodInfoPtr_get_HasMultipleDefinitions_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x000633C8 File Offset: 0x000615C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 864680, RefRangeEnd = 864681, XrefRangeStart = 864678, XrefRangeEnd = 864680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CommonNode<T>(T first, T second, Func<T, T> parent) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = first;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref first;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = second;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref second;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LabelInfo.MethodInfoStoreGeneric_CommonNode_Internal_Static_T_T_T_Func_2_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x000634CC File Offset: 0x000616CC
		// Note: this type is marked as 'beforefieldinit'.
		static LabelInfo()
		{
			Il2CppClassPointerStore<LabelInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LabelInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr);
			LabelInfo.NativeFieldInfoPtr__node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, "_node");
			LabelInfo.NativeFieldInfoPtr__label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, "_label");
			LabelInfo.NativeFieldInfoPtr__definitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, "_definitions");
			LabelInfo.NativeFieldInfoPtr__references = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, "_references");
			LabelInfo.NativeFieldInfoPtr__acrossBlockJump = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, "_acrossBlockJump");
			LabelInfo.NativeMethodInfoPtr__ctor_Internal_Void_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665524);
			LabelInfo.NativeMethodInfoPtr_GetLabel_Internal_BranchLabel_LightCompiler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665525);
			LabelInfo.NativeMethodInfoPtr_Reference_Internal_Void_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665526);
			LabelInfo.NativeMethodInfoPtr_Define_Internal_Void_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665527);
			LabelInfo.NativeMethodInfoPtr_ValidateJump_Private_Void_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665528);
			LabelInfo.NativeMethodInfoPtr_ValidateFinish_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665529);
			LabelInfo.NativeMethodInfoPtr_EnsureLabel_Private_Void_LightCompiler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665530);
			LabelInfo.NativeMethodInfoPtr_DefinedIn_Private_Boolean_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665531);
			LabelInfo.NativeMethodInfoPtr_get_HasDefinitions_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665532);
			LabelInfo.NativeMethodInfoPtr_FirstDefinition_Private_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665533);
			LabelInfo.NativeMethodInfoPtr_AddDefinition_Private_Void_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665534);
			LabelInfo.NativeMethodInfoPtr_get_HasMultipleDefinitions_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665535);
			LabelInfo.NativeMethodInfoPtr_CommonNode_Internal_Static_T_T_T_Func_2_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, 100665536);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00002075 File Offset: 0x00000275
		public LabelInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x00063664 File Offset: 0x00061864
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x00063698 File Offset: 0x00061898
		public unsafe LabelTarget _node
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__node);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__node), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x000636C0 File Offset: 0x000618C0
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x000636F4 File Offset: 0x000618F4
		public unsafe BranchLabel _label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__label);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BranchLabel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__label), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0006371C File Offset: 0x0006191C
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x00063750 File Offset: 0x00061950
		public unsafe Object _definitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__definitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__definitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x00063778 File Offset: 0x00061978
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x000637AC File Offset: 0x000619AC
		public unsafe List<LabelScopeInfo> _references
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__references);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LabelScopeInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__references), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x000637D4 File Offset: 0x000619D4
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x000637FC File Offset: 0x000619FC
		public unsafe bool _acrossBlockJump
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__acrossBlockJump);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LabelInfo.NativeFieldInfoPtr__acrossBlockJump)) = value;
			}
		}

		// Token: 0x04000C2F RID: 3119
		private static readonly IntPtr NativeFieldInfoPtr__node;

		// Token: 0x04000C30 RID: 3120
		private static readonly IntPtr NativeFieldInfoPtr__label;

		// Token: 0x04000C31 RID: 3121
		private static readonly IntPtr NativeFieldInfoPtr__definitions;

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeFieldInfoPtr__references;

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeFieldInfoPtr__acrossBlockJump;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_LabelTarget_0;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeMethodInfoPtr_GetLabel_Internal_BranchLabel_LightCompiler_0;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeMethodInfoPtr_Reference_Internal_Void_LabelScopeInfo_0;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeMethodInfoPtr_Define_Internal_Void_LabelScopeInfo_0;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr_ValidateJump_Private_Void_LabelScopeInfo_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFinish_Internal_Void_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_EnsureLabel_Private_Void_LightCompiler_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_DefinedIn_Private_Boolean_LabelScopeInfo_0;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDefinitions_Private_get_Boolean_0;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr_FirstDefinition_Private_LabelScopeInfo_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_AddDefinition_Private_Void_LabelScopeInfo_0;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeMethodInfoPtr_get_HasMultipleDefinitions_Private_get_Boolean_0;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeMethodInfoPtr_CommonNode_Internal_Static_T_T_T_Func_2_T_T_0;

		// Token: 0x020001D7 RID: 471
		[ObfuscatedName("System.Linq.Expressions.Interpreter.LabelInfo/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique : Object
		{
			// Token: 0x0600118B RID: 4491 RVA: 0x00063820 File Offset: 0x00061A20
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600118C RID: 4492 RVA: 0x0006386C File Offset: 0x00061A6C
			[CallerCount(0)]
			public unsafe LabelScopeInfo _ValidateJump_b__9_0(LabelScopeInfo b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeMethodInfoPtr__ValidateJump_b__9_0_Internal_LabelScopeInfo_LabelScopeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelScopeInfo>(intPtr3) : null;
				}
			}

			// Token: 0x0600118D RID: 4493 RVA: 0x000638DC File Offset: 0x00061ADC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique()
			{
				Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LabelInfo>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr);
				LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr, "<>9");
				LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr, "<>9__9_0");
				LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr, 100665538);
				LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeMethodInfoPtr__ValidateJump_b__9_0_Internal_LabelScopeInfo_LabelScopeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>.NativeClassPtr, 100665539);
			}

			// Token: 0x0600118E RID: 4494 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004AB RID: 1195
			// (get) Token: 0x0600118F RID: 4495 RVA: 0x00063958 File Offset: 0x00061B58
			// (set) Token: 0x06001190 RID: 4496 RVA: 0x00063983 File Offset: 0x00061B83
			public unsafe static LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004AC RID: 1196
			// (get) Token: 0x06001191 RID: 4497 RVA: 0x00063998 File Offset: 0x00061B98
			// (set) Token: 0x06001192 RID: 4498 RVA: 0x000639C3 File Offset: 0x00061BC3
			public unsafe static Func<LabelScopeInfo, LabelScopeInfo> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LabelScopeInfo, LabelScopeInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LabelInfo.ObjectCompilerGeneratedNPrivateSealedObFu2LaLaUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C41 RID: 3137
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000C42 RID: 3138
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04000C43 RID: 3139
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000C44 RID: 3140
			private static readonly IntPtr NativeMethodInfoPtr__ValidateJump_b__9_0_Internal_LabelScopeInfo_LabelScopeInfo_0;
		}

		// Token: 0x020001D8 RID: 472
		private sealed class MethodInfoStoreGeneric_CommonNode_Internal_Static_T_T_T_Func_2_T_T_0<T>
		{
			// Token: 0x04000C45 RID: 3141
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LabelInfo.NativeMethodInfoPtr_CommonNode_Internal_Static_T_T_T_Func_2_T_T_0, Il2CppClassPointerStore<LabelInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
