using System;

namespace MidiPlayerTK
{
	// Token: 0x020002D3 RID: 723
	public enum MPTKChordName
	{
		// Token: 0x04006946 RID: 26950
		Major,
		// Token: 0x04006947 RID: 26951
		Dim,
		// Token: 0x04006948 RID: 26952
		minor,
		// Token: 0x04006949 RID: 26953
		mSharp5,
		// Token: 0x0400694A RID: 26954
		M7no5,
		// Token: 0x0400694B RID: 26955
		Ssus2,
		// Token: 0x0400694C RID: 26956
		MSharp5,
		// Token: 0x0400694D RID: 26957
		Ssus4,
		// Token: 0x0400694E RID: 26958
		M7,
		// Token: 0x0400694F RID: 26959
		M6,
		// Token: 0x04006950 RID: 26960
		mb6b9,
		// Token: 0x04006951 RID: 26961
		madd9,
		// Token: 0x04006952 RID: 26962
		Dim7,
		// Token: 0x04006953 RID: 26963
		m7b5,
		// Token: 0x04006954 RID: 26964
		m6,
		// Token: 0x04006955 RID: 26965
		m7,
		// Token: 0x04006956 RID: 26966
		mM7,
		// Token: 0x04006957 RID: 26967
		mm7Sharp5,
		// Token: 0x04006958 RID: 26968
		mb6M7,
		// Token: 0x04006959 RID: 26969
		m9no5,
		// Token: 0x0400695A RID: 26970
		D7b5,
		// Token: 0x0400695B RID: 26971
		A7aug,
		// Token: 0x0400695C RID: 26972
		Aaug7,
		// Token: 0x0400695D RID: 26973
		S7b9sus,
		// Token: 0x0400695E RID: 26974
		Susb9,
		// Token: 0x0400695F RID: 26975
		MSharp5add9,
		// Token: 0x04006960 RID: 26976
		M7Sharp5,
		// Token: 0x04006961 RID: 26977
		S7sus4,
		// Token: 0x04006962 RID: 26978
		M7b9,
		// Token: 0x04006963 RID: 26979
		M9,
		// Token: 0x04006964 RID: 26980
		D7Sharp11,
		// Token: 0x04006965 RID: 26981
		M7b13,
		// Token: 0x04006966 RID: 26982
		M7b6,
		// Token: 0x04006967 RID: 26983
		M44445,
		// Token: 0x04006968 RID: 26984
		M9b,
		// Token: 0x04006969 RID: 26985
		m7Sharp11,
		// Token: 0x0400696A RID: 26986
		m7Sharp5Sharp9,
		// Token: 0x0400696B RID: 26987
		m7b5Sharp9,
		// Token: 0x0400696C RID: 26988
		D9b5,
		// Token: 0x0400696D RID: 26989
		m69,
		// Token: 0x0400696E RID: 26990
		m9,
		// Token: 0x0400696F RID: 26991
		mM9,
		// Token: 0x04006970 RID: 26992
		m9Sharp5,
		// Token: 0x04006971 RID: 26993
		m7Sharp11b,
		// Token: 0x04006972 RID: 26994
		mM7b6,
		// Token: 0x04006973 RID: 26995
		D7Sharp5b9,
		// Token: 0x04006974 RID: 26996
		D9b5x,
		// Token: 0x04006975 RID: 26997
		D9Sharp5,
		// Token: 0x04006976 RID: 26998
		D13b5,
		// Token: 0x04006977 RID: 26999
		S7sus4b9,
		// Token: 0x04006978 RID: 27000
		S7susb9,
		// Token: 0x04006979 RID: 27001
		MM9Sharp5,
		// Token: 0x0400697A RID: 27002
		S9sus4,
		// Token: 0x0400697B RID: 27003
		M7b5b9,
		// Token: 0x0400697C RID: 27004
		M7b9Sharp11,
		// Token: 0x0400697D RID: 27005
		M7b9b13,
		// Token: 0x0400697E RID: 27006
		M13b9,
		// Token: 0x0400697F RID: 27007
		M11,
		// Token: 0x04006980 RID: 27008
		M9Sharp11,
		// Token: 0x04006981 RID: 27009
		M9b13,
		// Token: 0x04006982 RID: 27010
		M13,
		// Token: 0x04006983 RID: 27011
		M7Sharp11b13,
		// Token: 0x04006984 RID: 27012
		M7b5b13,
		// Token: 0x04006985 RID: 27013
		m7Sharp9Sharp11,
		// Token: 0x04006986 RID: 27014
		m7Sharp9b13,
		// Token: 0x04006987 RID: 27015
		m13Sharp9,
		// Token: 0x04006988 RID: 27016
		m11b5,
		// Token: 0x04006989 RID: 27017
		m11,
		// Token: 0x0400698A RID: 27018
		m11Sharp5,
		// Token: 0x0400698B RID: 27019
		mBlues,
		// Token: 0x0400698C RID: 27020
		D7Sharp5b9Sharp11,
		// Token: 0x0400698D RID: 27021
		D9Sharp5Sharp11,
		// Token: 0x0400698E RID: 27022
		S7b9b13sus4,
		// Token: 0x0400698F RID: 27023
		S7sus4b9b13,
		// Token: 0x04006990 RID: 27024
		S13sus4,
		// Token: 0x04006991 RID: 27025
		M7b5b9b13,
		// Token: 0x04006992 RID: 27026
		M7b9Sharp11b13,
		// Token: 0x04006993 RID: 27027
		M7b9b13Sharp11,
		// Token: 0x04006994 RID: 27028
		M13b9Sharp11,
		// Token: 0x04006995 RID: 27029
		M9Sharp11b13,
		// Token: 0x04006996 RID: 27030
		M9b5b13,
		// Token: 0x04006997 RID: 27031
		M13Sharp11,
		// Token: 0x04006998 RID: 27032
		m13,
		// Token: 0x04006999 RID: 27033
		m7Sharp9Sharp11b13,
		// Token: 0x0400699A RID: 27034
		m13Sharp9Sharp11
	}
}
