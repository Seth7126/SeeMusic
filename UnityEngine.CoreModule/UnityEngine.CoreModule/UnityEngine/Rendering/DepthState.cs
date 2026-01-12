using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008DE RID: 2270
	[StructLayout(2)]
	public struct DepthState
	{
		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x000955D8 File Offset: 0x000937D8
		public unsafe static DepthState defaultValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843444, XrefRangeEnd = 843448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_DepthState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x0009561C File Offset: 0x0009381C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 843452, RefRangeEnd = 843456, XrefRangeStart = 843448, XrefRangeEnd = 843452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DepthState(bool writeEnabled = true, CompareFunction compareFunction = CompareFunction.Less)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref writeEnabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x00095674 File Offset: 0x00093874
		// (set) Token: 0x06002EB8 RID: 11960 RVA: 0x000958B8 File Offset: 0x00093AB8
		public unsafe CompareFunction compareFunction
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843456, RefRangeEnd = 843457, XrefRangeStart = 843456, XrefRangeEnd = 843456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthState.NativeMethodInfoPtr_get_compareFunction_Public_get_CompareFunction_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_CompareFunction = (sbyte)value;
			}
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x000956B8 File Offset: 0x000938B8
		[CallerCount(0)]
		public unsafe bool Equals(DepthState other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DepthState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x0009570C File Offset: 0x0009390C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843457, XrefRangeEnd = 843460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x00095764 File Offset: 0x00093964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843460, XrefRangeEnd = 843462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000957A8 File Offset: 0x000939A8
		// Note: this type is marked as 'beforefieldinit'.
		static DepthState()
		{
			Il2CppClassPointerStore<DepthState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "DepthState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DepthState>.NativeClassPtr);
			DepthState.NativeFieldInfoPtr_m_WriteEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthState>.NativeClassPtr, "m_WriteEnabled");
			DepthState.NativeFieldInfoPtr_m_CompareFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthState>.NativeClassPtr, "m_CompareFunction");
			DepthState.NativeMethodInfoPtr_get_defaultValue_Public_Static_get_DepthState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthState>.NativeClassPtr, 100666661);
			DepthState.NativeMethodInfoPtr__ctor_Public_Void_Boolean_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthState>.NativeClassPtr, 100666662);
			DepthState.NativeMethodInfoPtr_get_compareFunction_Public_get_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthState>.NativeClassPtr, 100666663);
			DepthState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DepthState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthState>.NativeClassPtr, 100666664);
			DepthState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthState>.NativeClassPtr, 100666665);
			DepthState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthState>.NativeClassPtr, 100666666);
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x00095878 File Offset: 0x00093A78
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DepthState>.NativeClassPtr, ref this));
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x0009588C File Offset: 0x00093A8C
		// (set) Token: 0x06002EB7 RID: 11959 RVA: 0x000958A9 File Offset: 0x00093AA9
		public bool writeEnabled
		{
			get
			{
				return Convert.ToBoolean(this.m_WriteEnabled);
			}
			set
			{
				this.m_WriteEnabled = Convert.ToByte(value);
			}
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x000958C4 File Offset: 0x00093AC4
		public static bool operator ==(DepthState left, DepthState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000958E0 File Offset: 0x00093AE0
		public static bool operator !=(DepthState left, DepthState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001CFA RID: 7418
		private static readonly IntPtr NativeFieldInfoPtr_m_WriteEnabled;

		// Token: 0x04001CFB RID: 7419
		private static readonly IntPtr NativeFieldInfoPtr_m_CompareFunction;

		// Token: 0x04001CFC RID: 7420
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultValue_Public_Static_get_DepthState_0;

		// Token: 0x04001CFD RID: 7421
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_CompareFunction_0;

		// Token: 0x04001CFE RID: 7422
		private static readonly IntPtr NativeMethodInfoPtr_get_compareFunction_Public_get_CompareFunction_0;

		// Token: 0x04001CFF RID: 7423
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DepthState_0;

		// Token: 0x04001D00 RID: 7424
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001D01 RID: 7425
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001D02 RID: 7426
		[FieldOffset(0)]
		public byte m_WriteEnabled;

		// Token: 0x04001D03 RID: 7427
		[FieldOffset(1)]
		public sbyte m_CompareFunction;
	}
}
