using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Playables
{
	// Token: 0x02000989 RID: 2441
	public sealed class ScriptPlayable<T> : ValueType where T : class, new()
	{
		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x000A8740 File Offset: 0x000A6940
		public unsafe static ScriptPlayable<T> Null
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 846229, RefRangeEnd = 846231, XrefRangeStart = 846224, XrefRangeEnd = 846229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_get_Null_Public_Static_get_ScriptPlayable_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ScriptPlayable<T>(intPtr);
			}
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x000A877C File Offset: 0x000A697C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846238, RefRangeEnd = 846241, XrefRangeStart = 846231, XrefRangeEnd = 846238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<T> Create(PlayableGraph graph, int inputCount = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_T_PlayableGraph_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ScriptPlayable<T>(intPtr);
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x000A87E0 File Offset: 0x000A69E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846248, RefRangeEnd = 846249, XrefRangeStart = 846241, XrefRangeEnd = 846248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<T> Create(PlayableGraph graph, T template, int inputCount = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = template;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref template;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_T_PlayableGraph_T_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return new ScriptPlayable<T>(intPtr2);
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x000A8898 File Offset: 0x000A6A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846249, XrefRangeEnd = 846285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableHandle CreateHandle(PlayableGraph graph, T template, int inputCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = template;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref template;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_T_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000A8954 File Offset: 0x000A6B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846285, XrefRangeEnd = 846295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateScriptInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_CreateScriptInstance_Private_Static_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x000A899C File Offset: 0x000A6B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846295, XrefRangeEnd = 846304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CloneScriptInstance(IPlayableBehaviour source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_CloneScriptInstance_Private_Static_Object_IPlayableBehaviour_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x000A89FC File Offset: 0x000A6BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846304, XrefRangeEnd = 846311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CloneScriptInstanceFromEngineObject(Object source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_CloneScriptInstanceFromEngineObject_Private_Static_Object_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x000A8A5C File Offset: 0x000A6C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846311, XrefRangeEnd = 846315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CloneScriptInstanceFromIClonable(ICloneable source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_CloneScriptInstanceFromIClonable_Private_Static_Object_ICloneable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x000A8ABC File Offset: 0x000A6CBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846327, RefRangeEnd = 846330, XrefRangeStart = 846315, XrefRangeEnd = 846327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptPlayable(PlayableHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000A8B20 File Offset: 0x000A6D20
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000A8B78 File Offset: 0x000A6D78
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 846335, RefRangeEnd = 846341, XrefRangeStart = 846330, XrefRangeEnd = 846335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetBehaviour()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_GetBehaviour_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000A8BCC File Offset: 0x000A6DCC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 846346, RefRangeEnd = 846351, XrefRangeStart = 846341, XrefRangeEnd = 846346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Playable(ScriptPlayable<T> playable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(playable));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_ScriptPlayable_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000A8C2C File Offset: 0x000A6E2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846357, RefRangeEnd = 846358, XrefRangeStart = 846351, XrefRangeEnd = 846357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator ScriptPlayable<T>(Playable playable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_op_Explicit_Public_Static_ScriptPlayable_1_T_Playable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ScriptPlayable<T>(intPtr);
			}
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000A8C7C File Offset: 0x000A6E7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846367, RefRangeEnd = 846368, XrefRangeStart = 846358, XrefRangeEnd = 846367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ScriptPlayable<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayable<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptPlayable_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000A8CF0 File Offset: 0x000A6EF0
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptPlayable()
		{
			Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "ScriptPlayable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr);
			ScriptPlayable<T>.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, "m_Handle");
			ScriptPlayable<T>.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, "m_NullPlayable");
			ScriptPlayable<T>.NativeMethodInfoPtr_get_Null_Public_Static_get_ScriptPlayable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667160);
			ScriptPlayable<T>.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_T_PlayableGraph_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667161);
			ScriptPlayable<T>.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_T_PlayableGraph_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667162);
			ScriptPlayable<T>.NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667163);
			ScriptPlayable<T>.NativeMethodInfoPtr_CreateScriptInstance_Private_Static_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667164);
			ScriptPlayable<T>.NativeMethodInfoPtr_CloneScriptInstance_Private_Static_Object_IPlayableBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667165);
			ScriptPlayable<T>.NativeMethodInfoPtr_CloneScriptInstanceFromEngineObject_Private_Static_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667166);
			ScriptPlayable<T>.NativeMethodInfoPtr_CloneScriptInstanceFromIClonable_Private_Static_Object_ICloneable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667167);
			ScriptPlayable<T>.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667168);
			ScriptPlayable<T>.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667169);
			ScriptPlayable<T>.NativeMethodInfoPtr_GetBehaviour_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667170);
			ScriptPlayable<T>.NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_ScriptPlayable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667171);
			ScriptPlayable<T>.NativeMethodInfoPtr_op_Explicit_Public_Static_ScriptPlayable_1_T_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667172);
			ScriptPlayable<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptPlayable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, 100667173);
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x00004B12 File Offset: 0x00002D12
		public ScriptPlayable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x000A8E9B File Offset: 0x000A709B
		public ScriptPlayable()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr))
		{
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060033E9 RID: 13289 RVA: 0x000A8EB0 File Offset: 0x000A70B0
		// (set) Token: 0x060033EA RID: 13290 RVA: 0x000A8ED8 File Offset: 0x000A70D8
		public unsafe PlayableHandle m_Handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptPlayable<T>.NativeFieldInfoPtr_m_Handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptPlayable<T>.NativeFieldInfoPtr_m_Handle)) = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060033EB RID: 13291 RVA: 0x000A8EFC File Offset: 0x000A70FC
		// (set) Token: 0x060033EC RID: 13292 RVA: 0x000A8F3F File Offset: 0x000A713F
		public unsafe static ScriptPlayable<T> m_NullPlayable
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(ScriptPlayable<T>.NativeFieldInfoPtr_m_NullPlayable, intPtr);
				return new ScriptPlayable<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptPlayable<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptPlayable<T>.NativeFieldInfoPtr_m_NullPlayable, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x040020EA RID: 8426
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040020EB RID: 8427
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x040020EC RID: 8428
		private static readonly IntPtr NativeMethodInfoPtr_get_Null_Public_Static_get_ScriptPlayable_1_T_0;

		// Token: 0x040020ED RID: 8429
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_T_PlayableGraph_Int32_0;

		// Token: 0x040020EE RID: 8430
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_T_PlayableGraph_T_Int32_0;

		// Token: 0x040020EF RID: 8431
		private static readonly IntPtr NativeMethodInfoPtr_CreateHandle_Private_Static_PlayableHandle_PlayableGraph_T_Int32_0;

		// Token: 0x040020F0 RID: 8432
		private static readonly IntPtr NativeMethodInfoPtr_CreateScriptInstance_Private_Static_Object_0;

		// Token: 0x040020F1 RID: 8433
		private static readonly IntPtr NativeMethodInfoPtr_CloneScriptInstance_Private_Static_Object_IPlayableBehaviour_0;

		// Token: 0x040020F2 RID: 8434
		private static readonly IntPtr NativeMethodInfoPtr_CloneScriptInstanceFromEngineObject_Private_Static_Object_Object_0;

		// Token: 0x040020F3 RID: 8435
		private static readonly IntPtr NativeMethodInfoPtr_CloneScriptInstanceFromIClonable_Private_Static_Object_ICloneable_0;

		// Token: 0x040020F4 RID: 8436
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0;

		// Token: 0x040020F5 RID: 8437
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x040020F6 RID: 8438
		private static readonly IntPtr NativeMethodInfoPtr_GetBehaviour_Public_T_0;

		// Token: 0x040020F7 RID: 8439
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Playable_ScriptPlayable_1_T_0;

		// Token: 0x040020F8 RID: 8440
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_ScriptPlayable_1_T_Playable_0;

		// Token: 0x040020F9 RID: 8441
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptPlayable_1_T_0;
	}
}
